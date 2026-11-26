using System;
using System.Globalization;
using System.Text;

namespace BarbershopApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int Capacity = 100;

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

            bool running = true;

            while (running)
            {
                ShowMenu();

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "2":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "3":
                    case "4":
                    case "5":
                    case "6":
                    case "7":
                    case "8":
                    case "9":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "10":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;

                    case "11":
                        ShowAbout();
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
            Console.WriteLine("1  - Показати всі записи");
            Console.WriteLine("2  - Додати запис");
            Console.WriteLine("3  - Знайти запис");
            Console.WriteLine("4  - Змінити запис");
            Console.WriteLine("5  - Видалити запис");
            Console.WriteLine("6  - Зведена таблиця");
            Console.WriteLine("7  - Зберегти у файл");
            Console.WriteLine("8  - Завантажити з файлу");
            Console.WriteLine("9  - Експорт у CSV");
            Console.WriteLine("10 - Заповнити тестовими даними");
            Console.WriteLine("11 - Про програму");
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

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input != null && input.Trim().Length >= 2)
                    return input.Trim();

                Console.WriteLine("Помилка: введіть текст (не менше 2 символів).");
            }
        }

        static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                    return result;

                Console.WriteLine("Помилка: введіть дату й час у форматі дд.мм.рррр гг:хх (наприклад, 25.11.2026 14:30).");
            }
        }

        static bool ReadBool(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input != null)
                {
                    string text = input.Trim().ToLower();
                    if (text == "так")
                        return true;
                    if (text == "ні")
                        return false;
                }

                Console.WriteLine("Помилка: введіть 'так' або 'ні'.");
            }
        }
    }
}