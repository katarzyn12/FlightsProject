using System;
using System.Collections.Generic;
using System.IO;
using FlightsApp.Models;
using FlightsApp.Services;
using Xunit;

namespace FlightsApp.Tests
{
    public class FlightTests
    {
        private DateTime CreateTime(int hour, int minute) => new DateTime(2026, 11, 29, hour, minute, 0);

        // 1. Тести методу HasAvailableSeats
        [Theory]
        [InlineData(10, 5, true)]
        [InlineData(10, 10, true)]
        [InlineData(10, 11, false)]
        public void HasAvailableSeats_ReturnsExpectedResult(int available, int required, bool expected)
        {
            var flight = new DomesticFlight("PS101", "Київ", CreateTime(10, 0), 1500m, available, "Київська");
            Assert.Equal(expected, flight.HasAvailableSeats(required));
        }

        [Fact]
        public void HasAvailableSeats_NegativeRequired_ThrowsArgumentOutOfRangeException()
        {
            var flight = new DomesticFlight("PS101", "Київ", CreateTime(10, 0), 1500m, 10, "Київська");
            Assert.Throws<ArgumentOutOfRangeException>(() => flight.HasAvailableSeats(-1));
        }

        // 2. Тести методу IsWithinPrice
        [Theory]
        [InlineData(2000, 2500, true)]
        [InlineData(2000, 2000, true)]
        [InlineData(2000, 1999.99, false)]
        public void IsWithinPrice_ReturnsExpectedResult(decimal price, decimal maxPrice, bool expected)
        {
            var flight = new InternationalFlight("LO762", "Варшава", CreateTime(12, 30), price, 20, "Польща");
            Assert.Equal(expected, flight.IsWithinPrice(maxPrice));
        }

        // 3. Тести методу MatchesDestination (перевірка регістру та пробілів)
        [Theory]
        [InlineData("Варшава", "варшава", true)]
        [InlineData("Варшава", "  ВАРШАВА  ", true)]
        [InlineData("Варшава", "Краків", false)]
        [InlineData("Варшава", "", false)]
        public void MatchesDestination_ReturnsExpectedResult(string actualDest, string searchDest, bool expected)
        {
            var flight = new InternationalFlight("LO762", actualDest, CreateTime(12, 30), 3000m, 15, "Польща");
            Assert.Equal(expected, flight.MatchesDestination(searchDest));
        }

        // 4. Тест сортування за часом відправлення
        [Fact]
        public void SortByDepartureTime_SortsFlightsAscending()
        {
            var service = new FlightService();
            var flights = new List<Flight>
            {
                new DomesticFlight("PS3", "Одеса", CreateTime(18, 45), 1800m, 12, "Одеська"),
                new InternationalFlight("LH1", "Мюнхен", CreateTime(08, 15), 4500m, 5, "Німеччина"),
                new DomesticFlight("PS2", "Дніпро", CreateTime(13, 00), 1600m, 8, "Дніпропетровська")
            };

            var sorted = service.SortByDepartureTime(flights);

            Assert.Equal("LH1", sorted[0].FlightNumber);
            Assert.Equal("PS2", sorted[1].FlightNumber);
            Assert.Equal("PS3", sorted[2].FlightNumber);
        }

        // 5. Тест відбору за пунктом призначення та ціною
        [Fact]
        public void FilterByDestinationAndPrice_ReturnsMatchingFlights()
        {
            var service = new FlightService();
            var flights = new List<Flight>
            {
                new InternationalFlight("LO1", "Варшава", CreateTime(09, 0), 2500m, 10, "Польща"),
                new InternationalFlight("LO2", "Варшава", CreateTime(15, 0), 4200m, 10, "Польща"),
                new InternationalFlight("FR3", "Краків", CreateTime(11, 0), 2100m, 10, "Польща")
            };

            var filtered = service.FilterByDestinationAndPrice(flights, "варшава", 3000m);

            Assert.Single(filtered);
            Assert.Equal("LO1", filtered[0].FlightNumber);
        }

        // 6. Тест обчислення суми вільних місць
        [Fact]
        public void GetTotalAvailableSeats_CalculatesCorrectSum()
        {
            var service = new FlightService();
            var flights = new List<Flight>
            {
                new DomesticFlight("PS1", "Київ", CreateTime(10, 0), 1500m, 12, "Київська"),
                new InternationalFlight("LH2", "Відень", CreateTime(14, 0), 3500m, 28, "Австрія")
            };

            int total = service.GetTotalAvailableSeats(flights);

            Assert.Equal(40, total);
        }

        // 7. Тест валідації (перевірка викидання ексепшнів)
        [Fact]
        public void FlightConstructor_NegativePrice_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new DomesticFlight("PS1", "Київ", CreateTime(10, 0), -100m, 10, "Київська"));
        }

        // 8. Тест XML та JSON серіалізації/десеріалізації поліморфного списку
        [Fact]
        public void Serialization_XmlAndJson_PreservesDerivedTypesAndData()
        {
            var storage = new FileStorageService("test_app.log");
            var originalFlights = new List<Flight>
            {
                new DomesticFlight("PS10", "Харків", CreateTime(09, 30), 1400m, 25, "Харківська"),
                new InternationalFlight("BA20", "Лондон", CreateTime(16, 10), 6200m, 7, "Велика Британія")
            };

            string jsonPath = "test_flights.json";
            string xmlPath = "test_flights.xml";

            try
            {
                storage.SaveToJson(jsonPath, originalFlights);
                var fromJson = storage.LoadFromJson(jsonPath);

                Assert.Equal(2, fromJson.Count);
                Assert.IsType<DomesticFlight>(fromJson[0]);
                Assert.IsType<InternationalFlight>(fromJson[1]);
                Assert.Equal("Харківська", ((DomesticFlight)fromJson[0]).Region);

                storage.SaveToXml(xmlPath, originalFlights);
                var fromXml = storage.LoadFromXml(xmlPath);

                Assert.Equal(2, fromXml.Count);
                Assert.IsType<DomesticFlight>(fromXml[0]);
                Assert.IsType<InternationalFlight>(fromXml[1]);
                Assert.Equal("Велика Британія", ((InternationalFlight)fromXml[1]).Country);
            }
            finally
            {
                if (File.Exists(jsonPath)) File.Delete(jsonPath);
                if (File.Exists(xmlPath)) File.Delete(xmlPath);
                if (File.Exists("test_app.log")) File.Delete("test_app.log");
            }
        }
    }
}