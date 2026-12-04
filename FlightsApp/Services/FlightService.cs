using System;
using System.Collections.Generic;
using System.Linq;
using FlightsApp.Models;

namespace FlightsApp.Services
{
    public class FlightService
    {
        // 1. Сортування рейсів за часом відправлення (за зростанням)
        public List<Flight> SortByDepartureTime(IEnumerable<Flight> flights)
        {
            if (flights == null)
                throw new ArgumentNullException(nameof(flights), "Список рейсів не може бути null.");

            return flights.OrderBy(f => f.DepartureTime).ToList();
        }

        // 2. Відбір рейсів за пунктом призначення та максимальною ціною
        public List<Flight> FilterByDestinationAndPrice(IEnumerable<Flight> flights, string destination, decimal maxPrice)
        {
            if (flights == null)
                throw new ArgumentNullException(nameof(flights), "Список рейсів не може бути null.");

            if (string.IsNullOrWhiteSpace(destination))
                throw new ArgumentException("Пункт призначення для пошуку не може бути порожнім.", nameof(destination));

            if (maxPrice < 0)
                throw new ArgumentOutOfRangeException(nameof(maxPrice), "Максимальна ціна не може бути від'ємною.");

            return flights
                .Where(f => f.MatchesDestination(destination) && f.IsWithinPrice(maxPrice))
                .ToList();
        }

        // 3. Обчислення загальної суми вільних місць
        public int GetTotalAvailableSeats(IEnumerable<Flight> flights)
        {
            if (flights == null)
                throw new ArgumentNullException(nameof(flights), "Список рейсів не може бути null.");

            return flights.Sum(f => f.AvailableSeats);
        }
    }
}