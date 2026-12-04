using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;
using FlightsApp.Models;

namespace FlightsApp.Services
{
    public class FileStorageService
    {
        private readonly string _logFilePath;

        public FileStorageService(string logFilePath = "app.log")
        {
            _logFilePath = logFilePath;
        }

        // Логування подій та помилок у файл
        public void Log(string message)
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
            File.AppendAllText(_logFilePath, logEntry, Encoding.UTF8);
        }

        // 1. Зчитування рейсів із текстового файлу
        public List<Flight> LoadFromTextFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Log($"ПОМИЛКА: Файл '{filePath}' не знайдено.");
                throw new FileNotFoundException($"Вхідний файл не знайдено: {filePath}", filePath);
            }

            var flights = new List<Flight>();
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                string[] parts = line.Split(';');
                if (parts.Length != 7)
                {
                    string err = $"Некоректний формат рядка #{i + 1}: очікувалось 7 полів, отримано {parts.Length}.";
                    Log($"ПОМИЛКА ПАРСИНГУ: {err}");
                    throw new FormatException(err);
                }

                try
                {
                    string type = parts[0].Trim();
                    string number = parts[1].Trim();
                    string destination = parts[2].Trim();
                    DateTime departureTime = DateTime.ParseExact(parts[3].Trim(), "HH:mm", CultureInfo.InvariantCulture);
                    decimal price = decimal.Parse(parts[4].Trim(), CultureInfo.InvariantCulture);
                    int seats = int.Parse(parts[5].Trim(), CultureInfo.InvariantCulture);
                    string extra = parts[6].Trim();

                    if (type.Equals("Domestic", StringComparison.OrdinalIgnoreCase))
                    {
                        flights.Add(new DomesticFlight(number, destination, departureTime, price, seats, extra));
                    }
                    else if (type.Equals("International", StringComparison.OrdinalIgnoreCase))
                    {
                        flights.Add(new InternationalFlight(number, destination, departureTime, price, seats, extra));
                    }
                    else
                    {
                        throw new FormatException($"Невідомий тип рейсу '{type}' у рядку #{i + 1}.");
                    }
                }
                catch (Exception ex)
                {
                    Log($"ПОМИЛКА У РЯДКУ #{i + 1}: {ex.Message}");
                    throw new FormatException($"Помилка обробки рядка #{i + 1}: {ex.Message}", ex);
                }
            }

            Log($"Успішно зчитано {flights.Count} рейсів із файлу '{filePath}'.");
            return flights;
        }

        // 2. Збереження звіту/результатів у текстовий файл
        public void SaveReportToTextFile(string filePath, string title, IEnumerable<Flight> flights, int? totalSeats = null)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"=== {title} ({DateTime.Now:dd.MM.yyyy HH:mm}) ===");

            foreach (var flight in flights)
            {
                sb.AppendLine(flight.ToString());
            }

            if (totalSeats.HasValue)
            {
                sb.AppendLine($"Загальна кількість вільних місць: {totalSeats.Value}");
            }

            sb.AppendLine(new string('-', 50));
            File.AppendAllText(filePath, sb.ToString(), Encoding.UTF8);
            Log($"Результати '{title}' записано у файл '{filePath}'.");
        }

        // 3. Серіалізація та десеріалізація у JSON
        public void SaveToJson(string filePath, List<Flight> flights)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(flights, options);
            File.WriteAllText(filePath, json, Encoding.UTF8);
            Log($"Серіалізовано {flights.Count} рейсів у JSON: '{filePath}'.");
        }

        public List<Flight> LoadFromJson(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"JSON-файл не знайдено: {filePath}", filePath);

            string json = File.ReadAllText(filePath, Encoding.UTF8);
            var flights = JsonSerializer.Deserialize<List<Flight>>(json) ?? new List<Flight>();
            Log($"Десеріалізовано {flights.Count} рейсів із JSON: '{filePath}'.");
            return flights;
        }

        // 4. Серіалізація та десеріалізація у XML
        public void SaveToXml(string filePath, List<Flight> flights)
        {
            var serializer = new XmlSerializer(typeof(List<Flight>));
            using var writer = new StreamWriter(filePath, false, Encoding.UTF8);
            serializer.Serialize(writer, flights);
            Log($"Серіалізовано {flights.Count} рейсів у XML: '{filePath}'.");
        }

        public List<Flight> LoadFromXml(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"XML-файл не знайдено: {filePath}", filePath);

            var serializer = new XmlSerializer(typeof(List<Flight>));
            using var reader = new StreamReader(filePath, Encoding.UTF8);
            var flights = (List<Flight>?)serializer.Deserialize(reader) ?? new List<Flight>();
            Log($"Десеріалізовано {flights.Count} рейсів із XML: '{filePath}'.");
            return flights;
        }
    }
}