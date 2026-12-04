using System;

namespace FlightsApp.Models
{
    public class DomesticFlight : Flight
    {
        private string _region = string.Empty;

        public string Region
        {
            get => _region;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Область не може бути порожньою.");
                _region = value.Trim();
            }
        }

        public DomesticFlight() { }

        public DomesticFlight(string flightNumber, string destination, DateTime departureTime, decimal price, int availableSeats, string region)
            : base(flightNumber, destination, departureTime, price, availableSeats)
        {
            Region = region;
        }

        public override string ToString()
        {
            return $"[Внутрішній] {base.ToString()} | Область: {Region}";
        }
    }
}