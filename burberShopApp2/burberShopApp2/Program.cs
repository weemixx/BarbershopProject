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
                        ShowStatistics(prices, count);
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
            Console.WriteLine("1 - Про програму");
            Console.WriteLine("2 - Таблиця вартості послуги");
            Console.WriteLine("3 - Завантаженість майстрів");
            Console.WriteLine("4 - Додати ціну послуги");
            Console.WriteLine("5 - Показати ціни послуг");
            Console.WriteLine("6 - Статистика цін");
            Console.WriteLine("7 - Пошук за діапазоном цін");
            Console.WriteLine("0 - Вихід");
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

        static void ShowStatistics(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Немає даних для розрахунку статистики.");
                return;
            }

            double sum = 0;
            double min = values[0];
            double max = values[0];

            for (int i = 0; i < count; i++)
            {
                sum += values[i];
                if (values[i] < min) min = values[i];
                if (values[i] > max) max = values[i];
            }

            double average = sum / count;

            Console.WriteLine("=== Статистика цін ===");
            Console.WriteLine($"Кількість записів: {count}");
            Console.WriteLine($"Загальна сума:     {sum:F2} грн");
            Console.WriteLine($"Середня ціна:      {average:F2} грн");
            Console.WriteLine($"Мінімальна ціна:   {min:F2} грн");
            Console.WriteLine($"Максимальна ціна:  {max:F2} грн");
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