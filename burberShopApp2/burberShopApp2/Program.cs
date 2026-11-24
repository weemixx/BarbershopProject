using System;
using System.Text;

namespace BarbershopApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            const int Capacity = 100;
            double[] prices = new double[Capacity];
            int count = 0;

            bool running = true;

            while (running)
            {
                ShowMenu();

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;

                    case "2":
                        double from = ReadDouble("Початковий час (хв, 10-120): ", 10, 120);
                        double to = ReadDouble("Кінцевий час (хв, від поч. до 240): ", from, 240);
                        double step = ReadDouble("Крок (хв, 1-30): ", 1, 30);
                        ShowCostTable(from, to, step);
                        Pause();
                        break;

                    case "3":
                        int rows = ReadInt("Введіть кількість майстрів (1-20): ", 1, 20);
                        int cols = ReadInt("Введіть кількість робочих днів (1-31): ", 1, 31);
                        ShowWorkloadTable(rows, cols);
                        Pause();
                        break;

                    case "4":
                        double newPrice = ReadDouble("Введіть ціну послуги (грн, 50-10000): ", 50, 10000);
                        int beforeCount = count;
                        AddValue(prices, ref count, newPrice, Capacity);
                        if (count > beforeCount)
                        {
                            Console.WriteLine($"Успішно додано! Поточна кількість записів: {count}");
                        }
                        Pause();
                        break;

                    case "5":
                        ShowPricesTable(prices, count);
                        Pause();
                        break;

                    case "6":
                        if (count == 0)
                        {
                            Console.WriteLine("Немає даних для розрахунку статистики.");
                        }
                        else
                        {
                            CalculateStatistics(prices, count, out double sum, out double average);
                            FindMax(prices, count, out double maxPrice, out int maxIndex);

                            Console.WriteLine("=== Статистика цін ===");
                            Console.WriteLine($"Кількість записів: {count}");
                            Console.WriteLine($"Загальна сума:     {sum:F2} грн");
                            Console.WriteLine($"Середня ціна:      {average:F2} грн");
                            Console.WriteLine($"Найдорожча послуга: {maxPrice:F2} грн (запис №{maxIndex + 1})");
                        }
                        Pause();
                        break;

                    case "7":
                        if (count == 0)
                        {
                            Console.WriteLine("Список цін порожній. Немає чого шукати.");
                        }
                        else
                        {
                            double minPrice = ReadDouble("Мінімальна ціна (50-10000): ", 50, 10000);
                            double maxPrice = ReadDouble($"Максимальна ціна ({minPrice}-10000): ", minPrice, 10000);
                            SearchByPriceRange(prices, count, minPrice, maxPrice);
                        }
                        Pause();
                        break;

                    case "8":
                        RunReferenceDemo();
                        Pause();
                        break;

                    case "9":
                        if (count == 0)
                        {
                            Console.WriteLine("Список цін порожній. Немає чого видаляти.");
                        }
                        else
                        {
                            ShowPricesTable(prices, count);
                            int number = ReadInt($"Введіть номер запису для видалення (1-{count}): ", 1, count);
                            RemoveAt(prices, ref count, number - 1);
                            Console.WriteLine($"Запис №{number} видалено. Залишилось записів: {count}");
                        }
                        Pause();
                        break;

                    case "10":
                        if (count < 2)
                        {
                            Console.WriteLine("Недостатньо записів для сортування (потрібно мінімум 2).");
                        }
                        else
                        {
                            SortPrices(prices, count);
                            Console.WriteLine("Ціни відсортовано за зростанням:");
                            ShowPricesTable(prices, count);
                        }
                        Pause();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("До побачення!");
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Барбершоп ===");
            Console.WriteLine("1  - Про програму");
            Console.WriteLine("2  - Таблиця вартості послуги");
            Console.WriteLine("3  - Завантаженість майстрів");
            Console.WriteLine("4  - Додати ціну послуги");
            Console.WriteLine("5  - Показати ціни послуг");
            Console.WriteLine("6  - Статистика цін (out)");
            Console.WriteLine("7  - Пошук за діапазоном цін");
            Console.WriteLine("8  - Дослід: значення vs посилання");
            Console.WriteLine("9  - Видалити ціну за номером");
            Console.WriteLine("10 - Відсортувати ціни за зростанням");
            Console.WriteLine("0  - Вихід");
            Console.Write("Ваш вибір: ");
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: Барбершоп (варіант 19)");
            Console.WriteLine("Головна сутність: Запис");
            Console.WriteLine("Перелік полів:");
            Console.WriteLine("- номер запису (int)");
            Console.WriteLine("- клієнт (string)");
            Console.WriteLine("- майстер (string)");
            Console.WriteLine("- код послуги з довідника (int)");
            Console.WriteLine("- дата й час (DateTime)");
            Console.WriteLine("- тривалість у хвилинах (int)");
            Console.WriteLine("- ціна (double)");
            Console.WriteLine("- чи виконано (bool)");
        }

        static void ShowCostTable(double from, double to, double step)
        {
            Console.WriteLine("Залежність ціни від тривалості стрижки:");
            Console.WriteLine($"{"Час (хв)",10} | {"Вартість (грн)",15}");
            Console.WriteLine(new string('-', 28));

            for (double x = from; x <= to + 1e-9; x += step)
            {
                double y = CalculatePrice(x);
                Console.WriteLine($"{x,10:F1} | {y,15:F2}");
            }
        }

        static void ShowWorkloadTable(int rows, int cols)
        {
            Console.WriteLine("\nЗавантаженість майстрів (к-сть клієнтів на день):");

            Console.Write($"{"Майстер",10}");
            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"| День {c,-2} ");
            }
            Console.WriteLine("| Підсумок");

            double[] colTotals = new double[cols];
            double grandTotal = 0;

            for (int r = 1; r <= rows; r++)
            {
                Console.Write($"{"№" + r,10}");
                double rowTotal = 0;

                for (int c = 1; c <= cols; c++)
                {
                    double clients = r + c * 0.5;
                    Console.Write($"| {clients,7:F1}");

                    rowTotal += clients;
                    colTotals[c - 1] += clients;
                }
                grandTotal += rowTotal;
                Console.WriteLine($"| {rowTotal,8:F1}");
            }

            Console.Write($"{"Всього",10}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"| {colTotals[c],7:F1}");
            }
            Console.WriteLine($"| {grandTotal,8:F1}");
        }

        static double CalculatePrice(double duration)
        {
            return 200.0 + (duration * 4.5);
        }

        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Місця більше немає (масив заповнений).");
                return;
            }
            values[count] = newValue;
            count++;
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
                return;

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }
            count--;
        }

        static void SortPrices(double[] values, int count)
        {
            for (int i = 0; i < count - 1; i++)
            {
                for (int j = 0; j < count - i - 1; j++)
                {
                    if (values[j] > values[j + 1])
                    {
                        double temp = values[j];
                        values[j] = values[j + 1];
                        values[j + 1] = temp;
                    }
                }
            }
        }

        static void ShowPricesTable(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список цін поки що порожній.");
                return;
            }

            Console.WriteLine($"{"№",4} | {"Ціна послуги (грн)",18}");
            Console.WriteLine(new string('-', 25));
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4} | {values[i],18:F2}");
            }
        }

        static void CalculateStatistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }
            average = count > 0 ? sum / count : 0;
        }

        static void FindMax(double[] values, int count, out double maxVal, out int maxIndex)
        {
            if (count <= 0)
            {
                maxVal = 0;
                maxIndex = -1;
                return;
            }

            maxVal = values[0];
            maxIndex = 0;
            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxVal)
                {
                    maxVal = values[i];
                    maxIndex = i;
                }
            }
        }

        static void SearchByPriceRange(double[] values, int count, double minPrice, double maxPrice)
        {
            Console.WriteLine($"\nРезультати пошуку в діапазоні від {minPrice:F2} до {maxPrice:F2} грн:");
            Console.WriteLine($"{"№",4} | {"Ціна послуги (грн)",18}");
            Console.WriteLine(new string('-', 25));

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (values[i] >= minPrice && values[i] <= maxPrice)
                {
                    Console.WriteLine($"{i + 1,4} | {values[i],18:F2}");
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine("Послуг у заданому діапазоні не знайдено.");
            }
            else
            {
                Console.WriteLine($"Знайдено записів: {found}");
            }
        }

        static void TryChangeInt(int value)
        {
            value += 100;
            Console.WriteLine($"  [Всередині TryChangeInt] value = {value}");
        }

        static void ChangeFirstElement(double[] values)
        {
            if (values.Length > 0)
            {
                values[0] += 100.0;
                Console.WriteLine($"  [Всередині ChangeFirstElement] values[0] = {values[0]:F2}");
            }
        }

        static void RunReferenceDemo()
        {
            Console.WriteLine("=== Дослід 1: Значимий тип (int без ref) ===");
            int haircutPrice = 300;
            Console.WriteLine($"До виклику:    haircutPrice = {haircutPrice}");
            TryChangeInt(haircutPrice);
            Console.WriteLine($"Після виклику: haircutPrice = {haircutPrice} (не змінилося, бо передалася копія)");

            Console.WriteLine("\n=== Дослід 2: Посилальний тип (масив double[]) ===");
            double[] demoPrices = { 300.0, 450.0, 600.0 };
            Console.WriteLine($"До виклику:    demoPrices[0] = {demoPrices[0]:F2}");
            ChangeFirstElement(demoPrices);
            Console.WriteLine($"Після виклику: demoPrices[0] = {demoPrices[0]:F2} (змінилося, бо передалося посилання)");
        }

        static int ReadInt(string prompt, int min, int max)
        {
            int result;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out result) && result >= min && result <= max)
                    return result;
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            double result;
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out result) && result >= min && result <= max)
                    return result;
                Console.WriteLine($"Помилка: введіть число від {min} до {max}.");
            }
        }
    }
}