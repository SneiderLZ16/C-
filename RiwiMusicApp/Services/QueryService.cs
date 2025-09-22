using System;
using System.Linq;
using RiwiMusicApp.Storage;

namespace RiwiMusicApp.Services
{
    public static class QueryService
    {
        public static void ConcertsByCity()
        {
            Ui.Title("Concerts by city");
            string city = Ui.Read("City");
            var list = DataStore.Concerts
                .Where(c => c.City.Equals(city, StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.Date)
                .ToList();

            if (list.Count == 0) { Ui.Warn("No concerts found for that city"); Ui.Pause(); return; }
            foreach (var c in list)
                Console.WriteLine($"[{c.Id}] {c.Name} - {c.Date:yyyy-MM-dd} - Price: {c.Price:C}");
            Ui.Pause();
        }

        public static void ConcertsByDateRange()
        {
            Ui.Title("Concerts by date range");
            var from = Ui.ReadDate("From (yyyy-MM-dd)");
            var to   = Ui.ReadDate("To   (yyyy-MM-dd)");
            if (to < from) { Ui.Warn("Invalid range: 'To' must be >= 'From'"); Ui.Pause(); return; }

            var list = DataStore.Concerts
                .Where(c => c.Date.Date >= from.Date && c.Date.Date <= to.Date)
                .OrderBy(c => c.Date)
                .ToList();

            if (list.Count == 0) { Ui.Warn("No concerts found in that range"); Ui.Pause(); return; }
            foreach (var c in list)
                Console.WriteLine($"[{c.Id}] {c.Name} - {c.City} - {c.Date:yyyy-MM-dd}");
            Ui.Pause();
        }

        public static void TopSellingConcert()
        {
            Ui.Title("Top-selling concert");
            var top = DataStore.Concerts
                .Select(c => new {
                    Concert = c,
                    Sold = DataStore.Sales.Where(s => s.ConcertId == c.Id).Sum(s => s.Quantity)
                })
                .OrderByDescending(x => x.Sold)
                .FirstOrDefault();

            if (top == null || top.Sold == 0) { Ui.Warn("No sales registered yet"); Ui.Pause(); return; }
            Console.WriteLine($"{top.Concert.Name} ({top.Concert.City} - {top.Concert.Date:yyyy-MM-dd}) | Sold: {top.Sold}");
            Ui.Pause();
        }

        public static void RevenueForConcert()
        {
            Ui.Title("Total revenue for a concert");
            int id = Ui.ReadInt("Concert Id");
            var concert = DataStore.Concerts.FirstOrDefault(c => c.Id == id);
            if (concert == null) { Ui.Warn("Concert not found"); return; }

            var revenue = DataStore.Sales.Where(s => s.ConcertId == id).Sum(s => s.Total);
            Console.WriteLine($"Revenue for '{concert.Name}': {revenue:C}");
            Ui.Pause();
        }

        public static void TopCustomerByPurchases()
        {
            Ui.Title("Top customer by purchases (count)");
            var top = DataStore.Customers
                .Select(cu => new {
                    Customer = cu,
                    Purchases = DataStore.Sales.Count(s => s.CustomerId == cu.Id)
                })
                .OrderByDescending(x => x.Purchases)
                .FirstOrDefault();

            if (top == null || top.Purchases == 0) { Ui.Warn("No purchases registered yet"); Ui.Pause(); return; }
            Console.WriteLine($"{top.Customer.FullName} | Doc: {top.Customer.Document} | Purchases: {top.Purchases}");
            Ui.Pause();
        }
    }
}
