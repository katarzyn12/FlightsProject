using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using FlightsApp.Models;
using FlightsApp.Services;

namespace FlightsApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string inputTxtPath = Path.Combine(AppContext.BaseDirectory, "flights.txt");
            string outputReportPath = "report.txt";
            string jsonPath = "flights.json";
            string xmlPath = "flights.xml";
            string logPath = "app.log";

            var flightService = new FlightService();
            var storageService = new FileStorageService(logPath);
            List<Flight> flights = new List<Flight>();

            // Автоматичне первинне зчитування 12 рейсів при запуску
            try
            {
                flights = storageService.LoadFromTextFile(inputTxtPath);
                Console.WriteLine($"Успішно завантажено {flights.Count} рейсів із файлу.\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при стартовому завантаженні: {ex.Message}");
            }

            bool isRunning = true;
            while (isRunning)
            {
                PrintMenu();
                Console.Write("Оберіть дію: ");
                string? choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            PrintFlights("Усі поточні рейси", flights);
                            break;

                        case "2":
                            var sorted = flightService.SortByDepartureTime(flights);
                            PrintFlights("Рейси, відсортовані за часом відправлення", sorted);
                            storageService.SaveReportToTextFile(outputReportPath, "Сортування за часом", sorted);
                            Console.WriteLine($"Результат збережено у '{outputReportPath}'.");
                            break;

                        case "3":
                            Console.Write("Введіть пункт призначення (наприклад, Варшава або Київ): ");
                            string dest = Console.ReadLine() ?? string.Empty;

                            Console.Write("Введіть максимальну ціну (грн): ");
                            string priceInput = Console.ReadLine()?.Replace(',', '.') ?? string.Empty;
                            if (!decimal.TryParse(priceInput, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal maxPrice))
                                throw new FormatException("Некоректне значення ціни.");

                            var filtered = flightService.FilterByDestinationAndPrice(flights, dest, maxPrice);
                            PrintFlights($"Відбір: пункт '{dest}', ціна до {maxPrice:F2} грн", filtered);
                            storageService.SaveReportToTextFile(outputReportPath, $"Відбір ({dest}, до {maxPrice} грн)", filtered);
                            Console.WriteLine($"Результат збережено у '{outputReportPath}'.");
                            break;

                        case "4":
                            int totalSeats = flightService.GetTotalAvailableSeats(flights);
                            Console.WriteLine($"Загальна сума вільних місць на всіх рейсах: {totalSeats}");
                            storageService.SaveReportToTextFile(outputReportPath, "Підрахунок місць", flights, totalSeats);
                            break;

                        case "5":
                            Console.Write("Введіть номер рейсу для перевірки місць (наприклад, PS101): ");
                            string flightNum = Console.ReadLine()?.Trim() ?? string.Empty;
                            var targetFlight = flights.Find(f => f.FlightNumber.Equals(flightNum, StringComparison.OrdinalIgnoreCase));
                            if (targetFlight == null)
                                throw new KeyNotFoundException($"Рейс із номером '{flightNum}' не знайдено.");

                            Console.Write("Скільки місць потрібно забронювати? ");
                            if (!int.TryParse(Console.ReadLine(), out int reqSeats))
                                throw new FormatException("Кількість місць має бути цілим числом.");

                            bool hasSeats = targetFlight.HasAvailableSeats(reqSeats);
                            Console.WriteLine(hasSeats
                                ? $"Так, на рейсі {targetFlight.FlightNumber} достатньо місць (доступно: {targetFlight.AvailableSeats})."
                                : $"Ні, місць недостатньо (доступно лише: {targetFlight.AvailableSeats}).");
                            break;

                        case "6":
                            storageService.SaveToJson(jsonPath, flights);
                            Console.WriteLine($"Дані серіалізовано у '{jsonPath}'.");
                            break;

                        case "7":
                            flights = storageService.LoadFromJson(jsonPath);
                            PrintFlights("Завантажено з JSON", flights);
                            break;

                        case "8":
                            storageService.SaveToXml(xmlPath, flights);
                            Console.WriteLine($"Дані серіалізовано у '{xmlPath}'.");
                            break;

                        case "9":
                            flights = storageService.LoadFromXml(xmlPath);
                            PrintFlights("Завантажено з XML", flights);
                            break;

                        case "0":
                            isRunning = false;
                            Console.WriteLine("Роботу завершено.");
                            break;

                        default:
                            Console.WriteLine("Невідома команда. Введіть цифру від 0 до 9.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    // Перехоплення та логування всіх винятків під час роботи користувача
                    storageService.Log($"ВИНЯТОК У МЕНЮ [{ex.GetType().Name}]: {ex.Message}");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"[Помилка]: {ex.Message}");
                    Console.ResetColor();
                }

                Console.WriteLine();
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine("=== МЕНЮ УПРАВЛІННЯ АВІАРЕЙСАМИ ===");
            Console.WriteLine("1. Показати всі рейси");
            Console.WriteLine("2. Відсортувати рейси за часом відправлення (+ зберегти у звіт)");
            Console.WriteLine("3. Відібрати рейси за пунктом призначення та максимальною ціною (+ зберегти у звіт)");
            Console.WriteLine("4. Обчислити загальну суму вільних місць");
            Console.WriteLine("5. Перевірити наявність потрібної кількості місць на конкретному рейсі");
            Console.WriteLine("6. Серіалізувати дані у JSON");
            Console.WriteLine("7. Десеріалізувати дані з JSON");
            Console.WriteLine("8. Серіалізувати дані в XML");
            Console.WriteLine("9. Десеріалізувати дані з XML");
            Console.WriteLine("0. Вихід");
        }

        private static void PrintFlights(string header, List<Flight> list)
        {
            Console.WriteLine($"--- {header} (Кількість: {list.Count}) ---");
            if (list.Count == 0)
            {
                Console.WriteLine("Рейсів за заданими критеріями не знайдено.");
                return;
            }

            foreach (var f in list)
            {
                Console.WriteLine(f);
            }
        }
    }
}