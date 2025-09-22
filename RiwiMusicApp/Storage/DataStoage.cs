using System.Collections.Generic;
using RiwiMusicApp.Models;

namespace RiwiMusicApp.Storage
{
    public static class DataStore
    {
        public static readonly List<Concert> Concerts = new();
        public static readonly List<Customer> Customers = new();
        public static readonly List<TicketSale> Sales = new();

        private static int _concertId = 1;
        private static int _customerId = 1;
        private static int _saleId = 1;

        public static int NextConcertId() => _concertId++;
        public static int NextCustomerId() => _customerId++;
        public static int NextSaleId() => _saleId++;
    }
}