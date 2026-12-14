using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace BarbershopApp
{
    internal class Program
    {
        const string CsvSeparator = ";";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;

            const int Capacity = 100;
            const int ServiceCatCapacity = 20;
            const int UserCapacity = 50;

            int[] ids = new int[Capacity];
            string[] clients = new string[Capacity];
            string[] masters = new string[Capacity];
            int[] serviceIds = new int[Capacity];
            DateTime[] dates = new DateTime[Capacity];
            int[] durations = new int[Capacity];
            double[] prices = new double[Capacity];
            bool[] isDone = new bool[Capacity];

            int count = 0;
            int nextId = 1;

            int[] serviceCatIds = new int[ServiceCatCapacity];
            string[] serviceCatNames = new string[ServiceCatCapacity];
            bool[] serviceCatActive = new bool[ServiceCatCapacity];

            int serviceCatCount = 0;
            int nextServiceCatId = 1;

            int[] userIds = new int[UserCapacity];
            string[] userLogins = new string[UserCapacity];
            int[] userHashes = new int[UserCapacity];
            string[] userFullNames = new string[UserCapacity];
            string[] userRoles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];

            int userCount = 0;
            int nextUserId = 1;

            bool hasUnsavedChanges = false;

            Console.WriteLine($"Папка файлів даних: {AppContext.BaseDirectory}");
            LoadAllData(
                serviceCatIds, serviceCatNames, serviceCatActive, ref serviceCatCount, ref nextServiceCatId, ServiceCatCapacity,
                ids, clients, masters, serviceIds, dates, durations, prices, isDone, ref count, ref nextId, Capacity,
                userIds, userLogins, userHashes, userFullNames, userRoles, userActive, ref userCount, ref nextUserId, UserCapacity,
                ref hasUnsavedChanges);
            Console.WriteLine();

            bool appRunning = true;

            while (appRunning)
            {
                int currentUserIndex = Authenticate(
                    userIds, userLogins, userHashes, userFullNames, userRoles, userActive,
                    ref userCount, ref nextUserId, UserCapacity,
                    ref hasUnsavedChanges);

                if (currentUserIndex == -1)
                {
                    if (ConfirmExitWithUnsavedCheck(
                        ref hasUnsavedChanges,
                        serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount,
                        ids, clients, masters, serviceIds, dates, durations, prices, isDone, count,
                        userIds, userLogins, userHashes, userFullNames, userRoles, userActive, userCount))
                    {
                        Console.WriteLine("До побачення!");
                        break;
                    }

                    Pause();
                    continue;
                }

                string currentRole = userRoles[currentUserIndex];
                bool sessionActive = true;

                while (sessionActive)
                {
                    ShowMenu(userLogins[currentUserIndex], currentRole, hasUnsavedChanges);

                    string choice = Normalize(Console.ReadLine());
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            ShowRecords(ids, clients, masters, serviceIds, dates, durations, prices, isDone, count, serviceCatIds, serviceCatNames, serviceCatCount);
                            Pause();
                            break;

                        case "2":
                            AddRecord(ids, clients, masters, serviceIds, dates, durations, prices, isDone, ref count, ref nextId, Capacity, serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "3":
                            SearchRecords(ids, clients, masters, serviceIds, dates, durations, prices, isDone, count, serviceCatIds, serviceCatNames, serviceCatCount);
                            Pause();
                            break;

                        case "4":
                            EditRecord(ids, clients, masters, serviceIds, dates, durations, prices, isDone, count, serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "5":
                            DeleteRecord(ids, clients, masters, serviceIds, dates, durations, prices, isDone, ref count, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "6":
                            ShowPivotTable(serviceIds, dates, prices, count, serviceCatIds, serviceCatNames, serviceCatCount);
                            Pause();
                            break;

                        case "7":
                            if (RequireAdmin(currentRole, "збереження у файл"))
                            {
                                SaveAllData(
                                    serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount,
                                    ids, clients, masters, serviceIds, dates, durations, prices, isDone, count,
                                    userIds, userLogins, userHashes, userFullNames, userRoles, userActive, userCount,
                                    ref hasUnsavedChanges);
                            }
                            Pause();
                            break;

                        case "8":
                            if (RequireAdmin(currentRole, "завантаження з файлу"))
                            {
                                string currentLogin = userLogins[currentUserIndex];

                                LoadAllData(
                                    serviceCatIds, serviceCatNames, serviceCatActive, ref serviceCatCount, ref nextServiceCatId, ServiceCatCapacity,
                                    ids, clients, masters, serviceIds, dates, durations, prices, isDone, ref count, ref nextId, Capacity,
                                    userIds, userLogins, userHashes, userFullNames, userRoles, userActive, ref userCount, ref nextUserId, UserCapacity,
                                    ref hasUnsavedChanges);

                                int reloadedIndex = FindUserIndexByLogin(userLogins, userCount, currentLogin);
                                if (reloadedIndex == -1 || !userActive[reloadedIndex])
                                {
                                    Console.WriteLine("Увага: поточного користувача не знайдено або вимкнено після завантаження. Потрібен повторний вхід.");
                                    sessionActive = false;
                                }
                                else
                                {
                                    currentUserIndex = reloadedIndex;
                                    currentRole = userRoles[currentUserIndex];
                                }
                            }
                            Pause();
                            break;

                        case "9":
                            ManageCsv(
                                ids, clients, masters, serviceIds, dates, durations, prices, isDone, ref count, ref nextId, Capacity,
                                serviceCatIds, serviceCatNames, serviceCatCount,
                                currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "10":
                            FillTestData(ids, clients, masters, serviceIds, dates, durations, prices, isDone, ref count, ref nextId, Capacity, serviceCatIds, serviceCatNames, serviceCatActive, ref serviceCatCount, ref nextServiceCatId, ServiceCatCapacity, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "11":
                            ShowAbout();
                            Pause();
                            break;

                        case "12":
                            ShowSummary(ids, masters, dates, durations, prices, isDone, count);
                            Pause();
                            break;

                        case "13":
                            ManageServices(serviceCatIds, serviceCatNames, serviceCatActive, ref serviceCatCount, ref nextServiceCatId, ServiceCatCapacity, currentRole, ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "14":
                            ExploreEncoding();
                            Pause();
                            break;

                        case "15":
                            ChangePassword(currentUserIndex, userLogins, userHashes, userCount, ref hasUnsavedChanges);
                            Pause();
                            break;

                        case "16":
                            sessionActive = false;
                            Console.WriteLine("Ви вийшли з облікового запису.");
                            Pause();
                            break;

                        case "0":
                            if (ConfirmExitWithUnsavedCheck(
                                ref hasUnsavedChanges,
                                serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount,
                                ids, clients, masters, serviceIds, dates, durations, prices, isDone, count,
                                userIds, userLogins, userHashes, userFullNames, userRoles, userActive, userCount))
                            {
                                sessionActive = false;
                                appRunning = false;
                                Console.WriteLine("До побачення!");
                            }
                            else
                            {
                                Pause();
                            }
                            break;

                        default:
                            Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                            Pause();
                            break;
                    }
                }
            }
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static string Escape(string value)
        {
            if (value == null)
                return "";

            bool needQuotes = value.Contains(CsvSeparator)
                || value.Contains("\"")
                || value.Contains("\n")
                || value.Contains("\r");

            if (!needQuotes)
                return value;

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        static string[] ParseCsvLine(string line, char separator, out bool unclosedQuote)
        {
            string[] temp = new string[line.Length + 1];
            int fieldCount = 0;
            string current = "";
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current += '"';
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current += c;
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (c == separator)
                    {
                        temp[fieldCount] = current;
                        fieldCount++;
                        current = "";
                    }
                    else
                    {
                        current += c;
                    }
                }
            }

            temp[fieldCount] = current;
            fieldCount++;
            unclosedQuote = inQuotes;

            string[] result = new string[fieldCount];
            for (int i = 0; i < fieldCount; i++)
            {
                result[i] = temp[i];
            }

            return result;
        }

        static bool LooksLikeCsvHeader(string[] parts)
        {
            if (parts.Length < 2)
                return false;

            string col0 = Normalize(parts[0]).ToLower();
            string col1 = Normalize(parts[1]).ToLower();

            return col0 == "номер" || col0 == "id" || col0 == "№"
                || col1 == "клієнт";
        }

        static void ManageCsv(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            ref int count, ref int nextId, int capacity,
            int[] serviceCatIds, string[] serviceCatNames, int serviceCatCount,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "робота з CSV"))
                return;

            Console.WriteLine("=== Робота з CSV ===");
            Console.WriteLine("1 - Експортувати записи у CSV");
            Console.WriteLine("2 - Імпортувати записи з CSV");
            Console.WriteLine("0 - Повернутися в головне меню");
            Console.Write("Ваш вибір: ");

            string choice = Normalize(Console.ReadLine());
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ExportCsv(
                        ids, clients, masters, serviceIds, dates, durations, prices, isDone, count,
                        serviceCatIds, serviceCatNames, serviceCatCount);
                    break;

                case "2":
                    ImportCsv(
                        ids, clients, masters, serviceIds, dates, durations, prices, isDone,
                        ref count, ref nextId, capacity,
                        serviceCatIds, serviceCatCount,
                        ref hasUnsavedChanges);
                    break;

                case "0":
                    break;

                default:
                    Console.WriteLine("Невідомий пункт меню CSV.");
                    break;
            }
        }

        static void ExportCsv(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone, int count,
            int[] serviceCatIds, string[] serviceCatNames, int serviceCatCount)
        {
            string path = PathTo("records.csv");

            if (count == 0)
            {
                Console.WriteLine("Увага: сховище порожнє. Буде створено CSV-файл лише із заголовком.");
            }

            string[] lines = new string[count + 1];
            lines[0] = string.Join(CsvSeparator,
                "Номер", "Клієнт", "Майстер", "Код послуги", "Послуга",
                "Дата й час", "Тривалість", "Ціна", "Виконано");

            for (int i = 0; i < count; i++)
            {
                string serviceName = GetServiceName(serviceIds[i], serviceCatIds, serviceCatNames, serviceCatCount);

                lines[i + 1] = string.Join(CsvSeparator,
                    ids[i].ToString(),
                    Escape(clients[i]),
                    Escape(masters[i]),
                    serviceIds[i].ToString(),
                    Escape(serviceName),
                    dates[i].ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
                    durations[i].ToString(),
                    prices[i].ToString("F2", CultureInfo.InvariantCulture),
                    isDone[i].ToString());
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Вивантажено записів: {count}");
                Console.WriteLine($"Файл: {path}");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: папку для збереження CSV-файлу не знайдено.");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на запис у файл (перевірте доступ до папки або атрибут «Тільки читання»).");
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося записати файл: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel або іншій програмі.");
            }
        }

        static void ImportCsv(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            ref int count, ref int nextId, int capacity,
            int[] serviceCatIds, int serviceCatCount,
            ref bool hasUnsavedChanges)
        {
            if (serviceCatCount == 0)
            {
                Console.WriteLine("Помилка: довідник послуг порожній. Спочатку завантажте дані (пункт 8) або додайте послуги (пункт 13).");
                return;
            }

            Console.WriteLine("Режим імпорту:");
            Console.WriteLine("1 - Додати прочитані записи до наявних");
            Console.WriteLine("2 - Замінити наявні записи даними з файлу");
            Console.WriteLine("0 - Скасувати");
            Console.Write("Ваш вибір: ");

            string modeChoice = Normalize(Console.ReadLine());
            bool replaceMode;

            if (modeChoice == "1")
            {
                replaceMode = false;
            }
            else if (modeChoice == "2")
            {
                replaceMode = true;
            }
            else if (modeChoice == "0")
            {
                Console.WriteLine("Імпорт скасовано.");
                return;
            }
            else
            {
                Console.WriteLine("Невідомий режим імпорту.");
                return;
            }

            Console.Write("Ім'я CSV-файлу [records.csv]: ");
            string fileName = Normalize(Console.ReadLine());
            if (fileName.Length == 0)
            {
                fileName = "records.csv";
            }

            string path = "";
            string[] lines;

            try
            {
                path = PathTo(fileName);
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Помилка: ім'я файлу містить недопустимі символи.");
                return;
            }
            catch (NotSupportedException)
            {
                Console.WriteLine("Помилка: формат шляху до файлу не підтримується.");
                return;
            }
            catch (PathTooLongException)
            {
                Console.WriteLine("Помилка: шлях до CSV-файлу занадто довгий.");
                return;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Помилка: файл {path} не знайдено.");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine("Помилка: папку з файлом CSV не знайдено.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на читання файлу CSV.");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл: {e.Message}");
                Console.WriteLine("Можливо, файл відкритий в Excel або іншій програмі.");
                return;
            }

            if (lines.Length == 0)
            {
                Console.WriteLine("Файл CSV порожній.");
                return;
            }

            int startIndex = 0;
            while (startIndex < lines.Length && string.IsNullOrWhiteSpace(lines[startIndex]))
            {
                startIndex++;
            }

            if (startIndex >= lines.Length)
            {
                Console.WriteLine("Файл CSV не містить даних.");
                return;
            }

            char sep = CsvSeparator[0];
            string[] firstParts = ParseCsvLine(lines[startIndex], sep, out _);
            if (LooksLikeCsvHeader(firstParts))
            {
                startIndex++;
            }

            int[] targetIds = replaceMode ? new int[capacity] : ids;
            string[] targetClients = replaceMode ? new string[capacity] : clients;
            string[] targetMasters = replaceMode ? new string[capacity] : masters;
            int[] targetServiceIds = replaceMode ? new int[capacity] : serviceIds;
            DateTime[] targetDates = replaceMode ? new DateTime[capacity] : dates;
            int[] targetDurations = replaceMode ? new int[capacity] : durations;
            double[] targetPrices = replaceMode ? new double[capacity] : prices;
            bool[] targetIsDone = replaceMode ? new bool[capacity] : isDone;

            int targetCount = replaceMode ? 0 : count;
            int targetNextId = replaceMode ? 1 : nextId;

            int totalRead = 0;
            int accepted = 0;
            int overflowCount = 0;
            string[] errors = new string[lines.Length];
            int errorCount = 0;

            for (int i = startIndex; i < lines.Length; i++)
            {
                int lineNumber = i + 1;

                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                totalRead++;

                if (targetCount >= capacity)
                {
                    overflowCount++;
                    continue;
                }

                string[] parts = ParseCsvLine(lines[i], sep, out bool unclosedQuote);
                if (unclosedQuote)
                {
                    errors[errorCount++] = $"рядок {lineNumber}: незакриті подвійні лапки у рядку CSV";
                    continue;
                }

                if (parts.Length != 9)
                {
                    errors[errorCount++] = $"рядок {lineNumber}: полів {parts.Length} замість 9";
                    continue;
                }

                string idText = parts[0].Trim();
                if (!int.TryParse(idText, out int id) || id <= 0)
                {
                    errors[errorCount++] = $"рядок {lineNumber}: «{idText}» не є додатним цілим числом";
                    continue;
                }

                if (FindIndexById(targetIds, targetCount, id) != -1)
                {
                    if (replaceMode)
                    {
                        errors[errorCount++] = $"рядок {lineNumber}: дублікат номера запису {id}";
                        continue;
                    }

                    id = targetNextId;
                }

                string client = Normalize(parts[1]);
                if (client.Length < 2 || client.Length > 60 || !LooksLikeName(client))
                {
                    errors[errorCount++] = $"рядок {lineNumber}: некоректний клієнт «{client}»";
                    continue;
                }

                string master = Normalize(parts[2]);
                if (master.Length < 2 || master.Length > 60 || !LooksLikeName(master))
                {
                    errors[errorCount++] = $"рядок {lineNumber}: некоректний майстер «{master}»";
                    continue;
                }

                string serviceIdText = parts[3].Trim();
                if (!int.TryParse(serviceIdText, out int serviceId)
                    || FindIndexById(serviceCatIds, serviceCatCount, serviceId) == -1)
                {
                    errors[errorCount++] = $"рядок {lineNumber}: код послуги «{serviceIdText}» не знайдено в довіднику";
                    continue;
                }

                string serviceNameCsv = Normalize(parts[4]);
                if (serviceNameCsv.Length < 2)
                {
                    errors[errorCount++] = $"рядок {lineNumber}: порожня або закоротка назва послуги";
                    continue;
                }

                string dateText = Normalize(parts[5]);
                if (!DateTime.TryParseExact(dateText, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
                    || !IsValidRecordDate(date))
                {
                    errors[errorCount++] = $"рядок {lineNumber}: дата й час «{dateText}» не існують, мають неправильний формат або виходять за межі";
                    continue;
                }

                string durationText = parts[6].Trim();
                if (!int.TryParse(durationText, out int duration) || duration < 10 || duration > 180)
                {
                    errors[errorCount++] = $"рядок {lineNumber}: тривалість «{durationText}» має бути цілим числом від 10 до 180";
                    continue;
                }

                string priceText = parts[7].Trim();
                if (!double.TryParse(priceText, NumberStyles.Float, CultureInfo.InvariantCulture, out double price)
                    || price < 50 || price > 10000)
                {
                    errors[errorCount++] = $"рядок {lineNumber}: ціна «{priceText}» має бути числом від 50 до 10000 (через крапку)";
                    continue;
                }

                string doneText = Normalize(parts[8]).ToLower();
                bool done;
                if (doneText == "true" || doneText == "так")
                {
                    done = true;
                }
                else if (doneText == "false" || doneText == "ні")
                {
                    done = false;
                }
                else
                {
                    errors[errorCount++] = $"рядок {lineNumber}: статус «{parts[8].Trim()}» має бути True/False або так/ні";
                    continue;
                }

                targetIds[targetCount] = id;
                targetClients[targetCount] = client;
                targetMasters[targetCount] = master;
                targetServiceIds[targetCount] = serviceId;
                targetDates[targetCount] = date;
                targetDurations[targetCount] = duration;
                targetPrices[targetCount] = price;
                targetIsDone[targetCount] = done;

                targetCount++;
                accepted++;

                if (id >= targetNextId)
                {
                    targetNextId = id + 1;
                }
            }

            if (replaceMode)
            {
                if (accepted > 0)
                {
                    for (int i = 0; i < targetCount; i++)
                    {
                        ids[i] = targetIds[i];
                        clients[i] = targetClients[i];
                        masters[i] = targetMasters[i];
                        serviceIds[i] = targetServiceIds[i];
                        dates[i] = targetDates[i];
                        durations[i] = targetDurations[i];
                        prices[i] = targetPrices[i];
                        isDone[i] = targetIsDone[i];
                    }

                    for (int i = targetCount; i < count; i++)
                    {
                        ids[i] = 0;
                        clients[i] = "";
                        masters[i] = "";
                        serviceIds[i] = 0;
                        dates[i] = default;
                        durations[i] = 0;
                        prices[i] = 0;
                        isDone[i] = false;
                    }

                    count = targetCount;
                    nextId = targetNextId;
                    hasUnsavedChanges = true;
                }
                else
                {
                    Console.WriteLine("\nУвага: у файлі немає жодного коректного запису. Наявні дані збережено без змін.");
                }
            }
            else if (accepted > 0)
            {
                count = targetCount;
                nextId = targetNextId;
                hasUnsavedChanges = true;
            }

            Console.WriteLine();
            Console.WriteLine("=== Звіт про імпорт CSV ===");
            Console.WriteLine($"Файл: {path}");
            Console.WriteLine($"Прочитано рядків: {totalRead}");
            Console.WriteLine($"Прийнято: {accepted}");
            Console.WriteLine($"Відкинуто через помилки: {errorCount}");

            if (overflowCount > 0)
            {
                Console.WriteLine($"Лишилося поза межами сховища (переповнення, місткість {capacity}): {overflowCount}");
            }

            for (int i = 0; i < errorCount; i++)
            {
                Console.WriteLine($"  {errors[i]}");
            }
        }

        static bool ConfirmExitWithUnsavedCheck(
            ref bool hasUnsavedChanges,
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive, int serviceCatCount,
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone, int count,
            int[] userIds, string[] userLogins, int[] userHashes,
            string[] userFullNames, string[] userRoles, bool[] userActive, int userCount)
        {
            if (!hasUnsavedChanges)
            {
                return true;
            }

            while (true)
            {
                Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні/скасувати): ");
                string answer = Normalize(Console.ReadLine()).ToLower();

                if (answer == "так")
                {
                    bool saved = SaveAllData(
                        serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount,
                        ids, clients, masters, serviceIds, dates, durations, prices, isDone, count,
                        userIds, userLogins, userHashes, userFullNames, userRoles, userActive, userCount,
                        ref hasUnsavedChanges);

                    if (saved)
                    {
                        return true;
                    }

                    Console.WriteLine("Не вдалося зберегти файли. Вихід скасовано, щоб не втратити дані.");
                    return false;
                }

                if (answer == "ні")
                {
                    return true;
                }

                if (answer == "скасувати")
                {
                    Console.WriteLine("Вихід скасовано.");
                    return false;
                }

                Console.WriteLine("Помилка: введіть 'так', 'ні' або 'скасувати'.");
            }
        }

        static bool SaveAllData(
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive, int serviceCatCount,
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone, int count,
            int[] userIds, string[] userLogins, int[] userHashes,
            string[] userFullNames, string[] userRoles, bool[] userActive, int userCount,
            ref bool hasUnsavedChanges)
        {
            bool categoriesOk = SaveCategories(serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount);
            bool recordsOk = SaveRecords(ids, clients, masters, serviceIds, dates, durations, prices, isDone, count);
            bool usersOk = SaveUsers(userIds, userLogins, userHashes, userFullNames, userRoles, userActive, userCount);

            if (categoriesOk && recordsOk && usersOk)
            {
                hasUnsavedChanges = false;
                return true;
            }

            return false;
        }

        static void LoadAllData(
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive,
            ref int serviceCatCount, ref int nextServiceCatId, int serviceCatCapacity,
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            ref int count, ref int nextId, int capacity,
            int[] userIds, string[] userLogins, int[] userHashes,
            string[] userFullNames, string[] userRoles, bool[] userActive,
            ref int userCount, ref int nextUserId, int userCapacity,
            ref bool hasUnsavedChanges)
        {
            LoadCategories(serviceCatIds, serviceCatNames, serviceCatActive, ref serviceCatCount, ref nextServiceCatId, serviceCatCapacity);
            LoadRecords(ids, clients, masters, serviceIds, dates, durations, prices, isDone, ref count, ref nextId, capacity, serviceCatIds, serviceCatCount);
            LoadUsers(userIds, userLogins, userHashes, userFullNames, userRoles, userActive, ref userCount, ref nextUserId, userCapacity);

            EnsureDefaultAdmin(
                userIds, userLogins, userHashes, userFullNames, userRoles, userActive,
                ref userCount, ref nextUserId, userCapacity);

            hasUnsavedChanges = false;
        }

        static bool SaveCategories(
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive,
            int serviceCatCount)
        {
            string path = PathTo("categories.txt");
            string[] lines = new string[serviceCatCount];

            for (int i = 0; i < serviceCatCount; i++)
            {
                string safeName = serviceCatNames[i].Replace(";", ",");
                lines[i] = serviceCatIds[i] + ";" + safeName + ";" + serviceCatActive[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено послуг у довіднику: {serviceCatCount} ({path}).");
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на запис довідника послуг (перевірте атрибут «Тільки читання»).");
                return false;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти довідник послуг: {e.Message}");
                return false;
            }
        }

        static void LoadCategories(
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive,
            ref int serviceCatCount, ref int nextServiceCatId, int serviceCatCapacity)
        {
            string path = PathTo("categories.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл довідника послуг (categories.txt) не знайдено, починаємо з порожнього довідника.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на читання довідника послуг.");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати довідник послуг: {e.Message}");
                return;
            }

            serviceCatCount = 0;
            nextServiceCatId = 1;
            int skipped = 0;
            int overflow = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                    continue;

                if (serviceCatCount == serviceCatCapacity)
                {
                    overflow++;
                    continue;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[0], out int id) || id <= 0)
                {
                    skipped++;
                    continue;
                }

                string name = Normalize(parts[1]);
                if (name.Length < 2)
                {
                    skipped++;
                    continue;
                }

                if (!bool.TryParse(parts[2], out bool active))
                {
                    skipped++;
                    continue;
                }

                bool duplicateId = false;
                for (int j = 0; j < serviceCatCount; j++)
                {
                    if (serviceCatIds[j] == id)
                    {
                        duplicateId = true;
                        break;
                    }
                }

                if (duplicateId)
                {
                    skipped++;
                    continue;
                }

                serviceCatIds[serviceCatCount] = id;
                serviceCatNames[serviceCatCount] = name;
                serviceCatActive[serviceCatCount] = active;
                serviceCatCount++;

                if (id >= nextServiceCatId)
                {
                    nextServiceCatId = id + 1;
                }
            }

            if (overflow > 0)
            {
                Console.WriteLine($"Увага: досягнуто ліміт довідника ({serviceCatCapacity}), не вмістилося рядків: {overflow}.");
            }

            Console.WriteLine($"Завантажено послуг у довідник: {serviceCatCount}" + (skipped > 0 ? $" (пропущено битих рядків: {skipped})." : "."));
        }

        static string RecordToLine(
            int id, string client, string master, int serviceId,
            DateTime date, int duration, double price, bool done)
        {
            string safeClient = client.Replace(";", ",");
            string safeMaster = master.Replace(";", ",");

            return id + ";"
                + safeClient + ";"
                + safeMaster + ";"
                + serviceId + ";"
                + date.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) + ";"
                + duration + ";"
                + price.ToString(CultureInfo.InvariantCulture) + ";"
                + done;
        }

        static bool SaveRecords(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            int count)
        {
            string path = PathTo("records.txt");
            string[] lines = new string[count];

            for (int i = 0; i < count; i++)
            {
                lines[i] = RecordToLine(
                    ids[i], clients[i], masters[i], serviceIds[i],
                    dates[i], durations[i], prices[i], isDone[i]);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено записів: {count} ({path}).");
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на запис файлу записів (перевірте атрибут «Тільки читання»).");
                return false;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти записи: {e.Message}");
                return false;
            }
        }

        static void LoadRecords(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            ref int count, ref int nextId, int capacity,
            int[] serviceCatIds, int serviceCatCount)
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл записів (records.txt) не знайдено, починаємо з порожнього сховища.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на читання файлу записів.");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл записів: {e.Message}");
                return;
            }

            count = 0;
            nextId = 1;
            int skipped = 0;
            int overflow = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                    continue;

                if (count == capacity)
                {
                    overflow++;
                    continue;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 8)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[0], out int id) || id <= 0)
                {
                    skipped++;
                    continue;
                }

                if (FindIndexById(ids, count, id) != -1)
                {
                    skipped++;
                    continue;
                }

                string client = Normalize(parts[1]);
                string master = Normalize(parts[2]);
                if (client.Length < 2 || client.Length > 60 || !LooksLikeName(client)
                    || master.Length < 2 || master.Length > 60 || !LooksLikeName(master))
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[3], out int serviceId)
                    || FindIndexById(serviceCatIds, serviceCatCount, serviceId) == -1)
                {
                    skipped++;
                    continue;
                }

                if (!DateTime.TryParseExact(parts[4], "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
                    || !IsValidRecordDate(date))
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[5], out int duration) || duration < 10 || duration > 180)
                {
                    skipped++;
                    continue;
                }

                if (!double.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture, out double price)
                    || price < 50 || price > 10000)
                {
                    skipped++;
                    continue;
                }

                if (!bool.TryParse(parts[7], out bool done))
                {
                    skipped++;
                    continue;
                }

                ids[count] = id;
                clients[count] = client;
                masters[count] = master;
                serviceIds[count] = serviceId;
                dates[count] = date;
                durations[count] = duration;
                prices[count] = price;
                isDone[count] = done;

                count++;
                if (id >= nextId)
                {
                    nextId = id + 1;
                }
            }

            if (overflow > 0)
            {
                Console.WriteLine($"Увага: досягнуто ліміт сховища ({capacity}), не вмістилося записів: {overflow}.");
            }

            Console.WriteLine($"Завантажено записів: {count}" + (skipped > 0 ? $" (пропущено битих рядків: {skipped})." : "."));
        }

        static bool SaveUsers(
            int[] userIds, string[] userLogins, int[] userHashes,
            string[] userFullNames, string[] userRoles, bool[] userActive,
            int userCount)
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];

            for (int i = 0; i < userCount; i++)
            {
                string safeFullName = userFullNames[i].Replace(";", ",");
                lines[i] = userIds[i] + ";"
                    + userLogins[i] + ";"
                    + userHashes[i] + ";"
                    + safeFullName + ";"
                    + userRoles[i] + ";"
                    + userActive[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount} ({path}).");
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на запис файлу користувачів (перевірте атрибут «Тільки читання»).");
                return false;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
                return false;
            }
        }

        static void LoadUsers(
            int[] userIds, string[] userLogins, int[] userHashes,
            string[] userFullNames, string[] userRoles, bool[] userActive,
            ref int userCount, ref int nextUserId, int userCapacity)
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл користувачів (users.txt) не знайдено, буде створено адміністратора за замовчуванням.");
                return;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Помилка: немає прав на читання файлу користувачів.");
                return;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося прочитати файл користувачів: {e.Message}");
                return;
            }

            userCount = 0;
            nextUserId = 1;
            int skipped = 0;
            int overflow = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                    continue;

                if (userCount == userCapacity)
                {
                    overflow++;
                    continue;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[0], out int id) || id <= 0)
                {
                    skipped++;
                    continue;
                }

                string login = parts[1].Trim();
                if (login.Length < 3 || login.Length > 20 || login.IndexOf(' ') >= 0)
                {
                    skipped++;
                    continue;
                }

                bool duplicate = false;
                for (int j = 0; j < userCount; j++)
                {
                    if (userIds[j] == id || string.Equals(userLogins[j], login, StringComparison.OrdinalIgnoreCase))
                    {
                        duplicate = true;
                        break;
                    }
                }

                if (duplicate)
                {
                    skipped++;
                    continue;
                }

                if (!int.TryParse(parts[2], out int hash))
                {
                    skipped++;
                    continue;
                }

                string fullName = Normalize(parts[3]);
                if (fullName.Length < 2)
                {
                    skipped++;
                    continue;
                }

                string role = Normalize(parts[4]).ToLower();
                if (role != "адміністратор" && role != "користувач")
                {
                    skipped++;
                    continue;
                }

                if (!bool.TryParse(parts[5], out bool active))
                {
                    skipped++;
                    continue;
                }

                userIds[userCount] = id;
                userLogins[userCount] = login;
                userHashes[userCount] = hash;
                userFullNames[userCount] = fullName;
                userRoles[userCount] = role;
                userActive[userCount] = active;

                userCount++;
                if (id >= nextUserId)
                {
                    nextUserId = id + 1;
                }
            }

            if (overflow > 0)
            {
                Console.WriteLine($"Увага: досягнуто ліміт користувачів ({userCapacity}), не вмістилося рядків: {overflow}.");
            }

            Console.WriteLine($"Завантажено користувачів: {userCount}" + (skipped > 0 ? $" (пропущено битих рядків: {skipped})." : "."));
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static string Normalize(string input)
        {
            if (input == null)
                return "";

            string result = input.Trim();

            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }

            return result;
        }

        static bool LooksLikeName(string value)
        {
            if (string.IsNullOrEmpty(value))
                return false;

            int letterCount = 0;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];

                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (c != ' ' && c != '-' && c != '\'' && c != '’')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static string Fit(string value, int width)
        {
            if (value == null)
                value = "";

            if (value.Length <= width)
                return value.PadRight(width);

            if (width <= 1)
                return value.Substring(0, width);

            return value.Substring(0, width - 1) + "…";
        }

        static bool MatchesText(string text, string query, bool startsWithOnly)
        {
            if (startsWithOnly)
            {
                return text.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }

            return text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static string AppendMatchField(string current, string fieldName)
        {
            if (current.Length == 0)
                return fieldName;

            return current + ", " + fieldName;
        }

        static bool IsAdmin(string role)
        {
            return string.Equals(role, "адміністратор", StringComparison.OrdinalIgnoreCase);
        }

        static bool RequireAdmin(string role, string actionName)
        {
            if (IsAdmin(role))
            {
                return true;
            }

            Console.WriteLine($"Доступ заборонено: дія «{actionName}» доступна лише адміністратору.");
            return false;
        }

        static int FindUserIndexByLogin(string[] userLogins, int userCount, string login)
        {
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(userLogins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        static bool IsValidPassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 4)
                return false;

            for (int i = 0; i < password.Length; i++)
            {
                if (!char.IsWhiteSpace(password[i]))
                    return true;
            }

            return false;
        }

        static int PasswordHash(string password)
        {
            unchecked
            {
                int hash = 7;
                for (int i = 0; i < password.Length; i++)
                {
                    hash = hash * 31 + (int)password[i];
                }

                return hash;
            }
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        static string ReadNewLogin(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input == null)
                    input = "";

                input = input.Trim();

                if (input.Length < minLength || input.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: логін має містити від {minLength} до {maxLength} символів.");
                    continue;
                }

                bool hasWhitespace = false;
                for (int i = 0; i < input.Length; i++)
                {
                    if (char.IsWhiteSpace(input[i]))
                    {
                        hasWhitespace = true;
                        break;
                    }
                }

                if (hasWhitespace)
                {
                    Console.WriteLine("Помилка: логін не може містити пробіли.");
                    continue;
                }

                return input;
            }
        }

        static void EnsureDefaultAdmin(
            int[] userIds, string[] userLogins, int[] userHashes,
            string[] userFullNames, string[] userRoles, bool[] userActive,
            ref int userCount, ref int nextUserId, int userCapacity)
        {
            if (userCount == 0 && userCapacity > 0)
            {
                userIds[0] = nextUserId;
                userLogins[0] = "admin";
                userHashes[0] = PasswordHash("admin123");
                userFullNames[0] = "Адміністратор системи";
                userRoles[0] = "адміністратор";
                userActive[0] = true;

                userCount = 1;
                nextUserId++;
            }
        }

        static int Authenticate(
            int[] userIds, string[] userLogins, int[] userHashes,
            string[] userFullNames, string[] userRoles, bool[] userActive,
            ref int userCount, ref int nextUserId, int userCapacity,
            ref bool hasUnsavedChanges)
        {
            while (true)
            {
                Console.WriteLine("=== Барбершоп: вхід у систему ===");
                Console.WriteLine("1 - Увійти");
                Console.WriteLine("2 - Зареєструватися");
                Console.WriteLine("0 - Вихід із програми");
                Console.Write("Ваш вибір: ");

                string choice = Normalize(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        int userIndex = LoginUser(userLogins, userHashes, userFullNames, userRoles, userActive, userCount);
                        if (userIndex != -1)
                        {
                            Pause();
                            return userIndex;
                        }
                        Pause();
                        break;

                    case "2":
                        RegisterUser(
                            userIds, userLogins, userHashes, userFullNames, userRoles, userActive,
                            ref userCount, ref nextUserId, userCapacity,
                            ref hasUnsavedChanges);
                        Pause();
                        break;

                    case "0":
                        return -1;

                    default:
                        Console.WriteLine("Немає такого пункту. Оберіть 1, 2 або 0.");
                        Pause();
                        break;
                }
            }
        }

        static bool RegisterUser(
            int[] userIds, string[] userLogins, int[] userHashes,
            string[] userFullNames, string[] userRoles, bool[] userActive,
            ref int userCount, ref int nextUserId, int userCapacity,
            ref bool hasUnsavedChanges)
        {
            Console.WriteLine("=== Реєстрація нового користувача ===");

            if (userCount == userCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login = ReadNewLogin("Логін (3-20 символів, без пробілів): ", 3, 20);

            if (FindUserIndexByLogin(userLogins, userCount, login) != -1)
            {
                Console.WriteLine("Такий логін уже зайнятий.");
                return false;
            }

            string password = ReadPassword("Пароль (щонайменше 4 символи, не самі пробіли): ");
            if (!IsValidPassword(password))
            {
                Console.WriteLine("Помилка: пароль має містити щонайменше 4 символи і не складатися лише з пробілів.");
                return false;
            }

            string fullName = ReadName("Прізвище та ім'я: ", 2, 40);

            userIds[userCount] = nextUserId;
            userLogins[userCount] = login;
            userHashes[userCount] = PasswordHash(password);
            userFullNames[userCount] = fullName;
            userRoles[userCount] = "користувач";
            userActive[userCount] = true;

            userCount++;
            nextUserId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Користувача {login} створено (роль: користувач). Тепер ви можете увійти.");
            return true;
        }

        static int LoginUser(
            string[] userLogins, int[] userHashes, string[] userFullNames,
            string[] userRoles, bool[] userActive, int userCount)
        {
            Console.WriteLine("=== Вхід у систему ===");
            Console.Write("Логін: ");
            string login = Normalize(Console.ReadLine());
            string password = ReadPassword("Пароль: ");

            if (login.Length == 0 || string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Неправильний логін або пароль.");
                return -1;
            }

            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(userLogins[i], login, StringComparison.OrdinalIgnoreCase)
                    && userHashes[i] == hash
                    && userActive[i])
                {
                    Console.WriteLine($"Вхід успішний! Вітаємо, {userFullNames[i]} ({userRoles[i]}).");
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static void ChangePassword(
            int currentUserIndex, string[] userLogins, int[] userHashes, int userCount,
            ref bool hasUnsavedChanges)
        {
            if (currentUserIndex < 0 || currentUserIndex >= userCount)
            {
                Console.WriteLine("Помилка: користувача не авторизовано.");
                return;
            }

            Console.WriteLine($"=== Зміна пароля ({userLogins[currentUserIndex]}) ===");
            string currentPassword = ReadPassword("Поточний пароль: ");

            if (PasswordHash(currentPassword) != userHashes[currentUserIndex])
            {
                Console.WriteLine("Помилка: неправильний поточний пароль.");
                return;
            }

            string newPassword = ReadPassword("Новий пароль (щонайменше 4 символи, не самі пробіли): ");
            if (!IsValidPassword(newPassword))
            {
                Console.WriteLine("Помилка: новий пароль має містити щонайменше 4 символи і не складатися лише з пробілів.");
                return;
            }

            string confirmPassword = ReadPassword("Повторіть новий пароль: ");
            if (newPassword != confirmPassword)
            {
                Console.WriteLine("Помилка: нові паролі не збігаються. Пароль не змінено.");
                return;
            }

            userHashes[currentUserIndex] = PasswordHash(newPassword);
            hasUnsavedChanges = true;
            Console.WriteLine("Пароль успішно змінено.");
        }

        static void ExploreEncoding()
        {
            Console.WriteLine("=== Дослід кодів символів (ASCII, Unicode, UTF-8) ===");
            Console.WriteLine("1 - Дослідити введений рядок");
            Console.WriteLine("2 - Демонстраційний набір (латиниця, кирилиця, цифра, пробіл, емодзі)");
            Console.WriteLine("3 - Перевірити відбитки паролів (PasswordHash та ReadPassword)");
            Console.Write("Ваш вибір: ");

            string choice = Normalize(Console.ReadLine());
            Console.WriteLine();

            if (choice == "1")
            {
                Console.Write("Введіть рядок для аналізу: ");
                string text = Console.ReadLine();

                if (string.IsNullOrEmpty(text))
                {
                    Console.WriteLine("Помилка: рядок не може бути порожнім.");
                    return;
                }

                Console.WriteLine();
                PrintCharCodeTable(text);
            }
            else if (choice == "2")
            {
                string mixedSample = "AzЇя7 €💈😀";
                Console.WriteLine($"Змішаний рядок: «{mixedSample}»");
                PrintCharCodeTable(mixedSample);

                Console.WriteLine("\n=== Порівняння трьох рядків по 6 символів ===");
                string[] samples = { "Barber", "Привіт", "Hi 💈😀🔥" };
                string[] notes =
                {
                    "лише латиниця (ASCII, по 1 байту)",
                    "лише кирилиця (по 2 байти)",
                    "3 ASCII (по 1) + 3 емодзі (по 4 байти)"
                };

                Console.WriteLine($"{"Рядок",-12} | {"Симв.",5} | {"Length",6} | {"UTF-8 байт",10} | {"Пояснення"}");
                Console.WriteLine(new string('-', 82));

                for (int i = 0; i < samples.Length; i++)
                {
                    int symbolCount = CountUnicodeSymbols(samples[i]);
                    int byteCount = Encoding.UTF8.GetByteCount(samples[i]);
                    Console.WriteLine($"{samples[i],-12} | {symbolCount,5} | {samples[i].Length,6} | {byteCount,10} | {notes[i]}");
                }
            }
            else if (choice == "3")
            {
                TestPasswordHashes();
            }
            else
            {
                Console.WriteLine("Невідомий варіант досліду.");
            }
        }

        static void TestPasswordHashes()
        {
            Console.WriteLine("=== Демонстрація відбитків чотирьох паролів ===");

            string[] testPasswords = { "barber19", "client2026", "91rebrab", "barber19" };
            string[] descriptions =
            {
                "правильний пароль (1-й раз)",
                "інший пароль",
                "ті самі символи в іншому порядку",
                "правильний пароль (2-й раз)"
            };

            Console.WriteLine($"{"Пароль",-14} | {"Відбиток (PasswordHash)",23} | {"Пояснення"}");
            Console.WriteLine(new string('-', 76));

            for (int i = 0; i < testPasswords.Length; i++)
            {
                int hash = PasswordHash(testPasswords[i]);
                Console.WriteLine($"{testPasswords[i],-14} | {hash,23} | {descriptions[i]}");
            }

            Console.WriteLine("\nПеревірка прихованого введення:");
            string entered = ReadPassword("Введіть тестовий пароль: ");
            Console.WriteLine($"Довжина введеного пароля: {entered.Length}, відбиток: {PasswordHash(entered)}");
        }

        static int CountUnicodeSymbols(string text)
        {
            int symbols = 0;
            for (int i = 0; i < text.Length;)
            {
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    i += 2;
                }
                else
                {
                    i += 1;
                }

                symbols++;
            }

            return symbols;
        }

        static void PrintCharCodeTable(string text)
        {
            Console.WriteLine($"{"Символ",-10} | {"Код (dec)",10} | {"Unicode",-10} | {"Байт у UTF-8",12}");
            Console.WriteLine(new string('-', 52));

            int symbolCount = 0;

            for (int i = 0; i < text.Length;)
            {
                string symbol;
                int code;
                int step;

                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    symbol = text.Substring(i, 2);
                    code = char.ConvertToUtf32(text, i);
                    step = 2;
                }
                else
                {
                    symbol = text[i].ToString();
                    code = (int)text[i];
                    step = 1;
                }

                int bytes = Encoding.UTF8.GetByteCount(symbol);
                string displaySymbol = symbol == " " ? "[пробіл]" : symbol;
                string unicodeHex = "U+" + code.ToString("X4");

                Console.WriteLine($"{displaySymbol,-10} | {code,10} | {unicodeHex,-10} | {bytes,12}");

                symbolCount++;
                i += step;
            }

            int totalBytes = Encoding.UTF8.GetByteCount(text);
            Console.WriteLine(new string('-', 52));
            Console.WriteLine($"Кількість символів (Юнікод): {symbolCount}");
            Console.WriteLine($"Довжина рядка (string.Length): {text.Length}");
            Console.WriteLine($"Загальний розмір у UTF-8: {totalBytes} байт(ів)");
        }

        static void ShowMenu(string currentLogin, string currentRole, bool hasUnsavedChanges)
        {
            bool admin = IsAdmin(currentRole);

            Console.WriteLine("=== Барбершоп ===");
            Console.WriteLine($"Користувач: {currentLogin} ({currentRole})");
            if (hasUnsavedChanges)
            {
                Console.WriteLine("Увага: є незбережені зміни (пункт 7 — зберегти).");
            }
            Console.WriteLine("1  - Показати всі записи");
            if (admin)
                Console.WriteLine("2  - Додати запис");
            Console.WriteLine("3  - Знайти запис");
            if (admin)
            {
                Console.WriteLine("4  - Змінити запис");
                Console.WriteLine("5  - Видалити запис");
            }
            Console.WriteLine("6  - Зведена таблиця");
            if (admin)
            {
                Console.WriteLine("7  - Зберегти у файл");
                Console.WriteLine("8  - Завантажити з файлу");
                Console.WriteLine("9  - Експорт / імпорт CSV");
                Console.WriteLine("10 - Заповнити тестовими даними");
            }
            Console.WriteLine("11 - Про програму");
            Console.WriteLine("12 - Підсумки");
            if (admin)
                Console.WriteLine("13 - Довідник послуг");
            Console.WriteLine("14 - Дослід кодів символів (UTF-8)");
            Console.WriteLine("15 - Змінити пароль");
            Console.WriteLine("16 - Вийти з облікового запису");
            Console.WriteLine("0  - Вихід із програми");
            Console.Write("Ваш вибір: ");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: Барбершоп (варіант 19)");
            Console.WriteLine("Сутності: Користувач, Запис, Послуга (довідник)");
            Console.WriteLine("\nПоля сутності «Запис»:");
            Console.WriteLine("- номер запису (int)");
            Console.WriteLine("- клієнт (string)");
            Console.WriteLine("- майстер (string)");
            Console.WriteLine("- код послуги з довідника (int)");
            Console.WriteLine("- дата й час (DateTime)");
            Console.WriteLine("- тривалість у хвилинах (int)");
            Console.WriteLine("- ціна (double)");
            Console.WriteLine("- чи виконано (bool)");
            Console.WriteLine("\nПоля сутності «Користувач»:");
            Console.WriteLine("- код (int)");
            Console.WriteLine("- логін (string)");
            Console.WriteLine("- відбиток пароля (int)");
            Console.WriteLine("- прізвище та ім'я (string)");
            Console.WriteLine("- роль (string)");
            Console.WriteLine("- чи активний (bool)");
            Console.WriteLine("\nОбмін даними: збереження у текстові файли (пункти 7-8) та експорт/імпорт CSV (пункт 9).");
        }

        static string GetServiceName(int id, int[] serviceCatIds, string[] serviceCatNames, int serviceCatCount)
        {
            for (int i = 0; i < serviceCatCount; i++)
            {
                if (serviceCatIds[i] == id)
                {
                    return serviceCatNames[i];
                }
            }

            return "(невідома)";
        }

        static bool HasActiveServices(bool[] serviceCatActive, int serviceCatCount)
        {
            for (int i = 0; i < serviceCatCount; i++)
            {
                if (serviceCatActive[i])
                {
                    return true;
                }
            }

            return false;
        }

        static bool IsActiveService(int id, int[] serviceCatIds, bool[] serviceCatActive, int serviceCatCount)
        {
            for (int i = 0; i < serviceCatCount; i++)
            {
                if (serviceCatIds[i] == id && serviceCatActive[i])
                {
                    return true;
                }
            }

            return false;
        }

        static void ShowActiveServices(int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive, int serviceCatCount)
        {
            Console.WriteLine("Доступні послуги:");
            for (int i = 0; i < serviceCatCount; i++)
            {
                if (serviceCatActive[i])
                {
                    Console.WriteLine($"  {serviceCatIds[i]} - {serviceCatNames[i]}");
                }
            }
        }

        static int ReadActiveServiceId(int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive, int serviceCatCount)
        {
            ShowActiveServices(serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount);

            while (true)
            {
                int id = ReadInt("Код послуги: ", 1, int.MaxValue);
                if (IsActiveService(id, serviceCatIds, serviceCatActive, serviceCatCount))
                {
                    return id;
                }

                Console.WriteLine("Помилка: оберіть код активної послуги зі списку вище.");
            }
        }

        static int ReadActiveServiceIdOrKeep(
            int currentId,
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive, int serviceCatCount)
        {
            string currentName = GetServiceName(currentId, serviceCatIds, serviceCatNames, serviceCatCount);
            ShowActiveServices(serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount);

            while (true)
            {
                Console.Write($"Код послуги [{currentId} - {currentName}]: ");
                string input = Normalize(Console.ReadLine());

                if (input.Length == 0)
                {
                    return currentId;
                }

                if (int.TryParse(input, out int id) && IsActiveService(id, serviceCatIds, serviceCatActive, serviceCatCount))
                {
                    return id;
                }

                Console.WriteLine("Помилка: введіть код активної послуги зі списку або натисніть Enter.");
            }
        }

        static void ManageServices(
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive,
            ref int serviceCatCount, ref int nextServiceCatId, int serviceCatCapacity,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "керування довідником послуг"))
                return;

            Console.WriteLine("=== Довідник послуг ===");
            Console.WriteLine("1 - Показати всі послуги");
            Console.WriteLine("2 - Додати послугу");
            Console.WriteLine("3 - Вимкнути послугу");
            Console.Write("Ваш вибір: ");

            string choice = Normalize(Console.ReadLine());
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowServiceCategories(serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount);
                    break;

                case "2":
                    AddServiceCategory(serviceCatIds, serviceCatNames, serviceCatActive, ref serviceCatCount, ref nextServiceCatId, serviceCatCapacity, currentRole, ref hasUnsavedChanges);
                    break;

                case "3":
                    DeactivateServiceCategory(serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount, currentRole, ref hasUnsavedChanges);
                    break;

                default:
                    Console.WriteLine("Невідомий пункт довідника.");
                    break;
            }
        }

        static void ShowServiceCategories(
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive,
            int serviceCatCount)
        {
            if (serviceCatCount == 0)
            {
                Console.WriteLine("Довідник послуг порожній.");
                return;
            }

            Console.WriteLine($"{"Код",4} | {"Назва послуги",-26} | {"Статус",-10}");
            Console.WriteLine(new string('-', 46));

            for (int i = 0; i < serviceCatCount; i++)
            {
                string status = serviceCatActive[i] ? "активна" : "вимкнена";
                Console.WriteLine($"{serviceCatIds[i],4} | {Fit(serviceCatNames[i], 26)} | {status,-10}");
            }

            Console.WriteLine(new string('-', 46));
            Console.WriteLine($"Позицій у довіднику: {serviceCatCount}.");
        }

        static void AddServiceCategory(
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive,
            ref int serviceCatCount, ref int nextServiceCatId, int serviceCatCapacity,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "додавання послуги"))
                return;

            if (serviceCatCount == serviceCatCapacity)
            {
                Console.WriteLine("Довідник послуг заповнений.");
                return;
            }

            string name = ReadServiceName("Назва послуги: ", 2, 60);

            for (int i = 0; i < serviceCatCount; i++)
            {
                if (string.Equals(serviceCatNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Помилка: послуга з такою назвою вже існує в довіднику.");
                    return;
                }
            }

            serviceCatIds[serviceCatCount] = nextServiceCatId;
            serviceCatNames[serviceCatCount] = name;
            serviceCatActive[serviceCatCount] = true;

            serviceCatCount++;
            nextServiceCatId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Додано послугу №{serviceCatIds[serviceCatCount - 1]}: \"{name}\".");
        }

        static void DeactivateServiceCategory(
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive,
            int serviceCatCount, string currentRole, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "вимкнення послуги"))
                return;

            if (serviceCatCount == 0)
            {
                Console.WriteLine("Довідник послуг порожній.");
                return;
            }

            ShowServiceCategories(serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount);
            Console.WriteLine();

            int id = ReadInt("Код послуги для вимкнення: ", 1, int.MaxValue);
            int index = FindIndexById(serviceCatIds, serviceCatCount, id);

            if (index == -1)
            {
                Console.WriteLine($"Послуги з кодом {id} немає в довіднику.");
                return;
            }

            if (!serviceCatActive[index])
            {
                Console.WriteLine($"Послуга \"{serviceCatNames[index]}\" вже вимкнена.");
                return;
            }

            serviceCatActive[index] = false;
            hasUnsavedChanges = true;
            Console.WriteLine($"Послугу №{id} (\"{serviceCatNames[index]}\") вимкнено.");
        }

        static void ShowPivotTable(
            int[] serviceIds, DateTime[] dates, double[] prices, int count,
            int[] serviceCatIds, string[] serviceCatNames, int serviceCatCount)
        {
            if (serviceCatCount == 0)
            {
                Console.WriteLine("Довідник послуг порожній. Немає рядків для зведеної таблиці.");
                return;
            }

            if (count == 0)
            {
                Console.WriteLine("Сховище записів порожнє. Немає даних для зведеної таблиці.");
                return;
            }

            Console.WriteLine("Режим зведеної таблиці:");
            Console.WriteLine("1 - Кількість записів");
            Console.WriteLine("2 - Сума цін (грн)");
            Console.Write("Ваш вибір: ");

            string modeChoice = Normalize(Console.ReadLine());
            Console.WriteLine();

            bool sumByPrice;
            if (modeChoice == "1")
            {
                sumByPrice = false;
            }
            else if (modeChoice == "2")
            {
                sumByPrice = true;
            }
            else
            {
                Console.WriteLine("Невідомий режим зведеної таблиці.");
                return;
            }

            double[,] grid = BuildPivotGrid(serviceIds, dates, prices, count, serviceCatIds, serviceCatCount, sumByPrice);
            PrintPivotTable(grid, serviceCatNames, sumByPrice);
        }

        static double[,] BuildPivotGrid(
            int[] serviceIds, DateTime[] dates, double[] prices, int count,
            int[] serviceCatIds, int serviceCatCount, bool sumByPrice)
        {
            double[,] grid = new double[serviceCatCount, 12];

            for (int k = 0; k < count; k++)
            {
                int row = FindIndexById(serviceCatIds, serviceCatCount, serviceIds[k]);
                int col = dates[k].Month - 1;

                if (row >= 0 && col >= 0 && col < 12)
                {
                    if (sumByPrice)
                    {
                        grid[row, col] += prices[k];
                    }
                    else
                    {
                        grid[row, col] += 1;
                    }
                }
            }

            return grid;
        }

        static void PrintPivotTable(double[,] grid, string[] serviceCatNames, bool sumByPrice)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            string[] monthNames = { "Січ", "Лют", "Бер", "Кві", "Тра", "Чер", "Лип", "Сер", "Вер", "Жов", "Лис", "Гру" };

            int cellWidth = sumByPrice ? 9 : 5;
            int totalWidth = sumByPrice ? 10 : 7;

            double[] rowTotals = new double[rows];
            double[] colTotals = new double[cols];
            double sumOfRowTotals = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    double value = grid[i, j];
                    rowTotals[i] += value;
                    colTotals[j] += value;

                    string cellText = sumByPrice ? value.ToString("F2") : value.ToString("F0");
                    if (cellText.Length + 2 > cellWidth)
                    {
                        cellWidth = cellText.Length + 2;
                    }
                }

                sumOfRowTotals += rowTotals[i];
                string rowTotalText = sumByPrice ? rowTotals[i].ToString("F2") : rowTotals[i].ToString("F0");
                if (rowTotalText.Length > totalWidth)
                {
                    totalWidth = rowTotalText.Length;
                }
            }

            double sumOfColTotals = 0;
            for (int j = 0; j < cols; j++)
            {
                sumOfColTotals += colTotals[j];
                string colText = sumByPrice ? colTotals[j].ToString("F2") : colTotals[j].ToString("F0");
                if (colText.Length + 2 > cellWidth)
                {
                    cellWidth = colText.Length + 2;
                }
            }

            string grandText = sumByPrice ? sumOfRowTotals.ToString("F2") : sumOfRowTotals.ToString("F0");
            if (grandText.Length > totalWidth)
            {
                totalWidth = grandText.Length;
            }

            string modeTitle = sumByPrice ? "сума цін у грн" : "кількість записів";

            Console.WriteLine($"=== Зведена таблиця ({modeTitle}) ===");
            Console.Write($"{"Послуга",-24} |");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{monthNames[j].PadLeft(cellWidth)}");
            }
            Console.WriteLine($" | {"Разом".PadLeft(totalWidth)}");

            int lineLength = 26 + cols * cellWidth + 3 + totalWidth;
            Console.WriteLine(new string('-', lineLength));

            for (int i = 0; i < rows; i++)
            {
                Console.Write($"{Fit(serviceCatNames[i], 24)} |");

                for (int j = 0; j < cols; j++)
                {
                    string cellText = sumByPrice ? grid[i, j].ToString("F2") : grid[i, j].ToString("F0");
                    Console.Write($"{cellText.PadLeft(cellWidth)}");
                }

                string rowTotalText = sumByPrice ? rowTotals[i].ToString("F2") : rowTotals[i].ToString("F0");
                Console.WriteLine($" | {rowTotalText.PadLeft(totalWidth)}");
            }

            Console.WriteLine(new string('-', lineLength));

            Console.Write($"{"Разом",-24} |");
            for (int j = 0; j < cols; j++)
            {
                string colText = sumByPrice ? colTotals[j].ToString("F2") : colTotals[j].ToString("F0");
                Console.Write($"{colText.PadLeft(cellWidth)}");
            }

            Console.WriteLine($" | {grandText.PadLeft(totalWidth)}");
            Console.WriteLine(new string('-', lineLength));

            if (sumByPrice)
            {
                Console.WriteLine($"Перевірка підсумків: сума рядків = {sumOfRowTotals:F2} грн, сума стовпців = {sumOfColTotals:F2} грн (збігаються).");
            }
            else
            {
                Console.WriteLine($"Перевірка підсумків: сума рядків = {sumOfRowTotals:F0}, сума стовпців = {sumOfColTotals:F0} (збігаються).");
            }
        }

        static void PrintTableHeader()
        {
            Console.WriteLine(
                $"{"№",3} | {"Клієнт",-18} | {"Майстер",-12} | {"Послуга",-24} | {"Дата й час",-16} | {"Хв",4} | {"Ціна",8} | {"Виконано",8}");
            Console.WriteLine(new string('-', 114));
        }

        static void PrintSearchTableHeader()
        {
            Console.WriteLine(
                $"{"№",3} | {"Клієнт",-18} | {"Майстер",-12} | {"Послуга",-24} | {"Дата й час",-16} | {"Хв",4} | {"Ціна",8} | {"Виконано",8} | {"Збіг у полі",-24}");
            Console.WriteLine(new string('-', 141));
        }

        static void PrintRecordRow(
            int id, string client, string master, int serviceId,
            DateTime date, int duration, double price, bool done,
            int[] serviceCatIds, string[] serviceCatNames, int serviceCatCount)
        {
            string doneText = done ? "так" : "ні";
            string dateText = date.ToString("dd.MM.yyyy HH:mm");
            string serviceName = GetServiceName(serviceId, serviceCatIds, serviceCatNames, serviceCatCount);

            Console.WriteLine(
                $"{id,3} | {Fit(client, 18)} | {Fit(master, 12)} | {Fit(serviceName, 24)} | {dateText,-16} | {duration,4} | {price,8:F2} | {doneText,8}");
        }

        static void PrintSearchRecordRow(
            int id, string client, string master, int serviceId,
            DateTime date, int duration, double price, bool done,
            int[] serviceCatIds, string[] serviceCatNames, int serviceCatCount,
            string matchedFields)
        {
            string doneText = done ? "так" : "ні";
            string dateText = date.ToString("dd.MM.yyyy HH:mm");
            string serviceName = GetServiceName(serviceId, serviceCatIds, serviceCatNames, serviceCatCount);

            Console.WriteLine(
                $"{id,3} | {Fit(client, 18)} | {Fit(master, 12)} | {Fit(serviceName, 24)} | {dateText,-16} | {duration,4} | {price,8:F2} | {doneText,8} | {Fit(matchedFields, 24)}");
        }

        static void ShowRecords(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            int count,
            int[] serviceCatIds, string[] serviceCatNames, int serviceCatCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintTableHeader();

            for (int i = 0; i < count; i++)
            {
                PrintRecordRow(
                    ids[i], clients[i], masters[i], serviceIds[i], dates[i], durations[i], prices[i], isDone[i],
                    serviceCatIds, serviceCatNames, serviceCatCount);
            }

            Console.WriteLine(new string('-', 114));
            Console.WriteLine($"Записів: {count}.");
        }

        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }

            return -1;
        }

        static void SearchRecords(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            int count,
            int[] serviceCatIds, string[] serviceCatNames, int serviceCatCount)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Шукати нічого.");
                return;
            }

            Console.WriteLine("Пошук записів:");
            Console.WriteLine("1 - За текстом (клієнт, майстер, послуга)");
            Console.WriteLine("2 - За діапазоном ціни");
            Console.Write("Ваш вибір: ");

            string choice = Normalize(Console.ReadLine());
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    SearchByTextAllFields(ids, clients, masters, serviceIds, dates, durations, prices, isDone, count, serviceCatIds, serviceCatNames, serviceCatCount);
                    break;

                case "2":
                    SearchByPriceRange(ids, clients, masters, serviceIds, dates, durations, prices, isDone, count, serviceCatIds, serviceCatNames, serviceCatCount);
                    break;

                default:
                    Console.WriteLine("Невідомий варіант пошуку.");
                    break;
            }
        }

        static void SearchByTextAllFields(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            int count,
            int[] serviceCatIds, string[] serviceCatNames, int serviceCatCount)
        {
            Console.WriteLine("Режим текстового пошуку:");
            Console.WriteLine("1 - Шукати будь-де в рядку");
            Console.WriteLine("2 - Шукати тільки з початку значення");
            Console.Write("Ваш вибір: ");

            string modeChoice = Normalize(Console.ReadLine());
            bool startsWithOnly;

            if (modeChoice == "1")
            {
                startsWithOnly = false;
            }
            else if (modeChoice == "2")
            {
                startsWithOnly = true;
            }
            else
            {
                Console.WriteLine("Невідомий режим пошуку.");
                return;
            }

            Console.Write("Введіть пошуковий запит: ");
            string query = Normalize(Console.ReadLine());

            if (query.Length == 0)
            {
                Console.WriteLine("Помилка: пошуковий запит не може бути порожнім.");
                return;
            }

            string modeLabel = startsWithOnly ? "тільки з початку значення" : "будь-де в рядку";
            Console.WriteLine($"\nРезультати пошуку за запитом «{query}» (режим: {modeLabel}):");

            int found = 0;

            for (int i = 0; i < count; i++)
            {
                string serviceName = GetServiceName(serviceIds[i], serviceCatIds, serviceCatNames, serviceCatCount);
                string matchedFields = "";

                if (MatchesText(clients[i], query, startsWithOnly))
                {
                    matchedFields = AppendMatchField(matchedFields, "Клієнт");
                }

                if (MatchesText(masters[i], query, startsWithOnly))
                {
                    matchedFields = AppendMatchField(matchedFields, "Майстер");
                }

                if (MatchesText(serviceName, query, startsWithOnly))
                {
                    matchedFields = AppendMatchField(matchedFields, "Послуга");
                }

                if (matchedFields.Length > 0)
                {
                    if (found == 0)
                    {
                        PrintSearchTableHeader();
                    }

                    PrintSearchRecordRow(
                        ids[i], clients[i], masters[i], serviceIds[i], dates[i], durations[i], prices[i], isDone[i],
                        serviceCatIds, serviceCatNames, serviceCatCount,
                        matchedFields);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 141));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void SearchByPriceRange(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            int count,
            int[] serviceCatIds, string[] serviceCatNames, int serviceCatCount)
        {
            double from = ReadDouble("Мінімальна ціна (грн): ", 0, 100000);
            double to = ReadDouble("Максимальна ціна (грн): ", 0, 100000);

            if (from > to)
            {
                Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                return;
            }

            Console.WriteLine();

            int found = 0;

            for (int i = 0; i < count; i++)
            {
                if (prices[i] >= from && prices[i] <= to)
                {
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }

                    PrintRecordRow(
                        ids[i], clients[i], masters[i], serviceIds[i], dates[i], durations[i], prices[i], isDone[i],
                        serviceCatIds, serviceCatNames, serviceCatCount);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"Записів із ціною від {from:F2} до {to:F2} грн не знайдено.");
            }
            else
            {
                Console.WriteLine(new string('-', 114));
                Console.WriteLine($"Знайдено записів: {found}.");
            }
        }

        static void EditRecord(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            int count,
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive, int serviceCatCount,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "зміна запису"))
                return;

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає записів для зміни.");
                return;
            }

            int id = ReadInt("Номер запису для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return;
            }

            string oldClient = clients[index];
            string oldMaster = masters[index];
            int oldServiceId = serviceIds[index];
            DateTime oldDate = dates[index];
            int oldDuration = durations[index];
            double oldPrice = prices[index];
            bool oldDone = isDone[index];

            Console.WriteLine($"\nРедагування запису №{ids[index]} (порожній Enter залишає поле без змін):");

            clients[index] = ReadNameOrKeep("Клієнт", clients[index], 2, 60);
            masters[index] = ReadNameOrKeep("Майстер", masters[index], 2, 60);

            if (HasActiveServices(serviceCatActive, serviceCatCount))
            {
                serviceIds[index] = ReadActiveServiceIdOrKeep(serviceIds[index], serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount);
            }
            else
            {
                Console.WriteLine("У довіднику немає активних послуг — послугу залишено без змін.");
            }

            dates[index] = ReadDateTimeOrKeep("Дата й час (дд.мм.рррр гг:хх)", dates[index]);
            durations[index] = ReadIntOrKeep("Тривалість у хвилинах (10-180)", durations[index], 10, 180);
            prices[index] = ReadDoubleOrKeep("Ціна (грн, 50-10000)", prices[index], 50, 10000);
            isDone[index] = ReadBoolOrKeep("Чи виконано (так/ні)", isDone[index]);

            if (clients[index] != oldClient
                || masters[index] != oldMaster
                || serviceIds[index] != oldServiceId
                || dates[index] != oldDate
                || durations[index] != oldDuration
                || prices[index] != oldPrice
                || isDone[index] != oldDone)
            {
                hasUnsavedChanges = true;
            }

            Console.WriteLine($"\nЗапис №{ids[index]} оновлено:");
            PrintTableHeader();
            PrintRecordRow(
                ids[index], clients[index], masters[index], serviceIds[index], dates[index], durations[index], prices[index], isDone[index],
                serviceCatIds, serviceCatNames, serviceCatCount);
        }

        static void DeleteRecord(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            ref int count, string currentRole, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "видалення запису"))
                return;

            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає записів для видалення.");
                return;
            }

            int id = ReadInt("Номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return;
            }

            Console.Write($"Справді видалити запис №{id} ({clients[index]})? (так/ні): ");
            string confirm = Normalize(Console.ReadLine()).ToLower();

            if (confirm != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                clients[i] = clients[i + 1];
                masters[i] = masters[i + 1];
                serviceIds[i] = serviceIds[i + 1];
                dates[i] = dates[i + 1];
                durations[i] = durations[i + 1];
                prices[i] = prices[i + 1];
                isDone[i] = isDone[i + 1];
            }

            count--;
            ids[count] = 0;
            clients[count] = "";
            masters[count] = "";
            serviceIds[count] = 0;
            dates[count] = default;
            durations[count] = 0;
            prices[count] = 0;
            isDone[count] = false;

            hasUnsavedChanges = true;
            Console.WriteLine($"Запис №{id} видалено. Залишилося записів: {count}.");
        }

        static void CalculateSummary(
            int[] ids, string[] masters, DateTime[] dates, int[] durations, double[] prices, bool[] isDone, int count,
            out double weeklyRevenue,
            out double maxPrice, out int maxPriceId,
            out double minPrice, out int minPriceId,
            out double averagePrice,
            out string[] uniqueMasters, out int[] masterCounts, out int[] masterMinutes, out int uniqueMasterCount)
        {
            if (count == 0)
            {
                weeklyRevenue = 0;
                maxPrice = 0;
                maxPriceId = -1;
                minPrice = 0;
                minPriceId = -1;
                averagePrice = 0;
                uniqueMasters = new string[0];
                masterCounts = new int[0];
                masterMinutes = new int[0];
                uniqueMasterCount = 0;
                return;
            }

            DateTime today = DateTime.Today;
            DateTime weekStart = today.AddDays(-6);

            weeklyRevenue = 0;
            double totalSum = 0;

            maxPrice = prices[0];
            maxPriceId = ids[0];
            minPrice = prices[0];
            minPriceId = ids[0];

            uniqueMasters = new string[count];
            masterCounts = new int[count];
            masterMinutes = new int[count];
            uniqueMasterCount = 0;

            for (int i = 0; i < count; i++)
            {
                totalSum += prices[i];

                if (prices[i] > maxPrice)
                {
                    maxPrice = prices[i];
                    maxPriceId = ids[i];
                }

                if (prices[i] < minPrice)
                {
                    minPrice = prices[i];
                    minPriceId = ids[i];
                }

                if (isDone[i] && dates[i].Date >= weekStart && dates[i].Date <= today)
                {
                    weeklyRevenue += prices[i];
                }

                int foundIndex = -1;
                for (int j = 0; j < uniqueMasterCount; j++)
                {
                    if (string.Equals(uniqueMasters[j], masters[i], StringComparison.OrdinalIgnoreCase))
                    {
                        foundIndex = j;
                        break;
                    }
                }

                if (foundIndex == -1)
                {
                    uniqueMasters[uniqueMasterCount] = masters[i];
                    masterCounts[uniqueMasterCount] = 1;
                    masterMinutes[uniqueMasterCount] = durations[i];
                    uniqueMasterCount++;
                }
                else
                {
                    masterCounts[foundIndex]++;
                    masterMinutes[foundIndex] += durations[i];
                }
            }

            averagePrice = totalSum / count;
        }

        static void ShowSummary(
            int[] ids, string[] masters, DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Немає даних для підрахунку підсумків.");
                return;
            }

            CalculateSummary(
                ids, masters, dates, durations, prices, isDone, count,
                out double weeklyRevenue,
                out double maxPrice, out int maxPriceId,
                out double minPrice, out int minPriceId,
                out double averagePrice,
                out string[] uniqueMasters, out int[] masterCounts, out int[] masterMinutes, out int uniqueMasterCount);

            Console.WriteLine("=== Підсумки по барбершопу ===");
            Console.WriteLine($"Кількість записів: {count}");
            Console.WriteLine($"Виторг за тиждень (виконані записи): {weeklyRevenue:F2} грн");
            Console.WriteLine($"Найдорожчий запис: {maxPrice:F2} грн (запис №{maxPriceId})");
            Console.WriteLine($"Найдешевший запис: {minPrice:F2} грн (запис №{minPriceId})");
            Console.WriteLine($"Середня ціна запису: {averagePrice:F2} грн");

            Console.WriteLine("\nЗавантаженість майстрів:");
            for (int i = 0; i < uniqueMasterCount; i++)
            {
                Console.WriteLine($"- {Fit(uniqueMasters[i], 12)}: {masterCounts[i]} запис(ів), {masterMinutes[i]} хв");
            }
        }

        static void AddRecord(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            ref int count, ref int nextId, int capacity,
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive, int serviceCatCount,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "додавання запису"))
                return;

            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене. Додати новий запис неможливо.");
                return;
            }

            if (!HasActiveServices(serviceCatActive, serviceCatCount))
            {
                Console.WriteLine("Помилка: у довіднику немає активних послуг. Спочатку додайте послугу (пункт 13).");
                return;
            }

            string client = ReadName("Клієнт: ", 2, 60);
            string master = ReadName("Майстер: ", 2, 60);
            int serviceId = ReadActiveServiceId(serviceCatIds, serviceCatNames, serviceCatActive, serviceCatCount);
            DateTime date = ReadDateTime("Дата й час (дд.мм.рррр гг:хх): ");
            int duration = ReadInt("Тривалість у хвилинах (10-180): ", 10, 180);
            double price = ReadDouble("Ціна (грн, 50-10000): ", 50, 10000);
            bool done = ReadBool("Чи виконано (так/ні): ");

            ids[count] = nextId;
            clients[count] = client;
            masters[count] = master;
            serviceIds[count] = serviceId;
            dates[count] = date;
            durations[count] = duration;
            prices[count] = price;
            isDone[count] = done;

            count++;
            nextId++;
            hasUnsavedChanges = true;

            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
        }

        static void FillTestData(
            int[] ids, string[] clients, string[] masters, int[] serviceIds,
            DateTime[] dates, int[] durations, double[] prices, bool[] isDone,
            ref int count, ref int nextId, int capacity,
            int[] serviceCatIds, string[] serviceCatNames, bool[] serviceCatActive,
            ref int serviceCatCount, ref int nextServiceCatId, int serviceCatCapacity,
            string currentRole, ref bool hasUnsavedChanges)
        {
            if (!RequireAdmin(currentRole, "заповнення тестовими даними"))
                return;

            if (count + 6 > capacity)
            {
                Console.WriteLine("Недостатньо місця у сховищі для тестових записів.");
                return;
            }

            if (serviceCatCount == 0 && serviceCatCapacity >= 5)
            {
                string[] defaultServices =
                {
                    "Чоловіча стрижка",
                    "Стрижка бороди",
                    "Комплекс стрижка і борода",
                    "Королівське гоління",
                    "Дитяча стрижка"
                };

                for (int i = 0; i < defaultServices.Length; i++)
                {
                    serviceCatIds[serviceCatCount] = nextServiceCatId;
                    serviceCatNames[serviceCatCount] = defaultServices[i];
                    serviceCatActive[serviceCatCount] = true;
                    serviceCatCount++;
                    nextServiceCatId++;
                }

                hasUnsavedChanges = true;
                Console.WriteLine("Довідник послуг заповнено 5 базовими позиціями.");
            }

            int[] activeServiceIds = new int[serviceCatCount];
            int activeCount = 0;
            for (int i = 0; i < serviceCatCount; i++)
            {
                if (serviceCatActive[i])
                {
                    activeServiceIds[activeCount] = serviceCatIds[i];
                    activeCount++;
                }
            }

            if (activeCount == 0)
            {
                Console.WriteLine("Помилка: у довіднику немає активних послуг для створення тестових записів.");
                return;
            }

            string[] testClients = { "Іван Петренко", "Олег Коваленко", "Максим Бондар", "Дмитро Шевченко", "Андрій Ткаченко", "Сергій Мельник" };
            string[] testMasters = { "Олександр", "Тарас", "Олександр", "Богдан", "Тарас", "Олександр" };
            int[] testServiceOffsets = { 0, 1, 2, 0, 3, 1 };
            DateTime today = DateTime.Today;
            DateTime[] testDates =
            {
                today.AddDays(-1).AddHours(10),
                today.AddDays(-2).AddHours(12).AddMinutes(30),
                today.AddDays(-3).AddHours(15),
                today.AddDays(-4).AddHours(11),
                today.AddMonths(-1).AddHours(14),
                today.AddMonths(-2).AddHours(16).AddMinutes(30)
            };
            int[] testDurations = { 45, 30, 60, 45, 50, 35 };
            double[] testPrices = { 450, 300, 650, 450, 500, 350 };
            bool[] testDone = { true, true, true, true, true, false };

            for (int i = 0; i < testClients.Length; i++)
            {
                ids[count] = nextId;
                clients[count] = testClients[i];
                masters[count] = testMasters[i];
                serviceIds[count] = activeServiceIds[testServiceOffsets[i] % activeCount];
                dates[count] = testDates[i];
                durations[count] = testDurations[i];
                prices[count] = testPrices[i];
                isDone[count] = testDone[i];

                count++;
                nextId++;
            }

            hasUnsavedChanges = true;
            Console.WriteLine($"Додано 6 тестових записів. Всього записів: {count}.");
        }

        static bool TryParseDoubleInvariant(string input, out double result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            string normalized = input.Replace(',', '.');
            const NumberStyles style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

            if (!double.TryParse(normalized, style, CultureInfo.InvariantCulture, out result))
                return false;

            return !double.IsNaN(result) && !double.IsInfinity(result);
        }

        static bool IsValidRecordDate(DateTime date)
        {
            DateTime minDate = new DateTime(2020, 1, 1);
            return date >= minDate && date <= DateTime.Now;
        }

        static int ReadInt(string prompt, int min, int max)
        {
            int result;
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());
                if (int.TryParse(input, out result) && result >= min && result <= max)
                    return result;

                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());

                if (TryParseDoubleInvariant(input, out double result) && result >= min && result <= max)
                    return result;

                Console.WriteLine($"Помилка: введіть число від {min} до {max} (крапка або кома для дробової частини).");
            }
        }

        static string ReadName(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: потрібно щонайменше {minLength} символи.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів.");
                    continue;
                }

                if (!LooksLikeName(value))
                {
                    Console.WriteLine("Помилка: дозволені лише літери, пробіли, дефіс і апостроф (не менше 2 літер).");
                    continue;
                }

                return value;
            }
        }

        static string ReadServiceName(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Normalize(Console.ReadLine());

                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: потрібно щонайменше {minLength} символи.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів.");
                    continue;
                }

                int letterCount = 0;
                for (int i = 0; i < value.Length; i++)
                {
                    if (char.IsLetter(value[i]))
                    {
                        letterCount++;
                    }
                }

                if (letterCount < 2)
                {
                    Console.WriteLine("Помилка: назва послуги має містити щонайменше 2 літери.");
                    continue;
                }

                return value;
            }
        }

        static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());

                if (!DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    Console.WriteLine("Помилка: введіть існуючу дату й час у форматі дд.мм.рррр гг:хх (наприклад, 25.11.2026 14:30).");
                    continue;
                }

                if (!IsValidRecordDate(result))
                {
                    Console.WriteLine("Помилка: дата має бути не раніше 01.01.2020 і не в майбутньому.");
                    continue;
                }

                return result;
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Normalize(Console.ReadLine()).ToLower();

                if (text == "так")
                    return true;
                if (text == "ні")
                    return false;

                Console.WriteLine("Помилка: введіть 'так' або 'ні'.");
            }
        }

        static string ReadNameOrKeep(string label, string current, int minLength, int maxLength)
        {
            while (true)
            {
                Console.Write($"{label} [{current}]: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    return current;

                string value = Normalize(input);

                if (value.Length < minLength)
                {
                    Console.WriteLine($"Помилка: потрібно щонайменше {minLength} символи або натисніть Enter.");
                    continue;
                }

                if (value.Length > maxLength)
                {
                    Console.WriteLine($"Помилка: не більше {maxLength} символів або натисніть Enter.");
                    continue;
                }

                if (!LooksLikeName(value))
                {
                    Console.WriteLine("Помилка: дозволені лише літери, пробіли, дефіс і апостроф (не менше 2 літер).");
                    continue;
                }

                return value;
            }
        }

        static int ReadIntOrKeep(string label, int current, int min, int max)
        {
            while (true)
            {
                Console.Write($"{label} [{current}]: ");
                string input = Normalize(Console.ReadLine());

                if (input.Length == 0)
                    return current;

                if (int.TryParse(input, out int result) && result >= min && result <= max)
                    return result;

                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max} або натисніть Enter.");
            }
        }

        static double ReadDoubleOrKeep(string label, double current, double min, double max)
        {
            while (true)
            {
                Console.Write($"{label} [{current:F2}]: ");
                string input = Normalize(Console.ReadLine());

                if (input.Length == 0)
                    return current;

                if (TryParseDoubleInvariant(input, out double result) && result >= min && result <= max)
                    return result;

                Console.WriteLine($"Помилка: введіть число від {min} до {max} або натисніть Enter.");
            }
        }

        static DateTime ReadDateTimeOrKeep(string label, DateTime current)
        {
            string currentText = current.ToString("dd.MM.yyyy HH:mm");
            while (true)
            {
                Console.Write($"{label} [{currentText}]: ");
                string input = Normalize(Console.ReadLine());

                if (input.Length == 0)
                    return current;

                if (!DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    Console.WriteLine("Помилка: введіть існуючу дату й час у форматі дд.мм.рррр гг:хх або натисніть Enter.");
                    continue;
                }

                if (!IsValidRecordDate(result))
                {
                    Console.WriteLine("Помилка: дата має бути не раніше 01.01.2020 і не в майбутньому (або натисніть Enter).");
                    continue;
                }

                return result;
            }
        }

        static bool ReadBoolOrKeep(string label, bool current)
        {
            string currentText = current ? "так" : "ні";
            while (true)
            {
                Console.Write($"{label} [{currentText}]: ");
                string input = Normalize(Console.ReadLine());

                if (input.Length == 0)
                    return current;

                string text = input.ToLower();
                if (text == "так")
                    return true;
                if (text == "ні")
                    return false;

                Console.WriteLine("Помилка: введіть 'так', 'ні' або натисніть Enter.");
            }
        }
    }
}