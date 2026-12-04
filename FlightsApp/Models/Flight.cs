using System;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace FlightsApp.Models
{
    // Атрибути для поліморфної серіалізації в XML та JSON
    [XmlInclude(typeof(DomesticFlight))]
    [XmlInclude(typeof(InternationalFlight))]
    [JsonDerivedType(typeof(DomesticFlight), typeDiscriminator: "domestic")]
    [JsonDerivedType(typeof(InternationalFlight), typeDiscriminator: "international")]
    public abstract class Flight
    {
        private string _flightNumber = string.Empty;
        private string _destination = string.Empty;
        private decimal _price;
        private int _availableSeats;

        public string FlightNumber
        {
            get => _flightNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Номер рейсу не може бути порожнім.");
                _flightNumber = value.Trim();
            }
        }

        public string Destination
        {
            get => _destination;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Пункт призначення не може бути порожнім.");
                _destination = value.Trim();
            }
        }

        public DateTime DepartureTime { get; set; }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Price), "Ціна не може бути від'ємною.");
                _price = value;
            }
        }

        public int AvailableSeats
        {
            get => _availableSeats;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(AvailableSeats), "Кількість місць не може бути від'ємною.");
                _availableSeats = value;
            }
        }

        // Порожній конструктор необхідний для XML/JSON десеріалізації
        protected Flight() { }

        protected Flight(string flightNumber, string destination, DateTime departureTime, decimal price, int availableSeats)
        {
            FlightNumber = flightNumber;
            Destination = destination;
            DepartureTime = departureTime;
            Price = price;
            AvailableSeats = availableSeats;
        }

        // Обов'язкові методи за умовою завдання
        public bool HasAvailableSeats(int requiredSeats)
        {
            if (requiredSeats < 0)
                throw new ArgumentOutOfRangeException(nameof(requiredSeats), "Потрібна кількість місць не може бути від'ємною.");
            return AvailableSeats >= requiredSeats;
        }

        public bool IsWithinPrice(decimal maxPrice)
        {
            if (maxPrice < 0)
                throw new ArgumentOutOfRangeException(nameof(maxPrice), "Максимальний бюджет не може бути від'ємним.");
            return Price <= maxPrice;
        }

        public bool MatchesDestination(string destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
                return false;
            return string.Equals(Destination, destination.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"Рейс {FlightNumber} | Пункт: {Destination} | Час: {DepartureTime:HH:mm} | Ціна: {Price:F2} грн | Вільних місць: {AvailableSeats}";
        }
    }
}