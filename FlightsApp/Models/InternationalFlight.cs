using System;

namespace FlightsApp.Models
{
    public class InternationalFlight : Flight
    {
        private string _country = string.Empty;

        public string Country
        {
            get => _country;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Країна не може бути порожньою.");
                _country = value.Trim();
            }
        }

        public InternationalFlight() { }

        public InternationalFlight(string flightNumber, string destination, DateTime departureTime, decimal price, int availableSeats, string country)
            : base(flightNumber, destination, departureTime, price, availableSeats)
        {
            Country = country;
        }

        public override string ToString()
        {
            return $"[Міжнародний] {base.ToString()} | Країна: {Country}";
        }
    }
}