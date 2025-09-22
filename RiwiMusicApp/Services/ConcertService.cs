using System;
using System.Linq;
using RiwiMusicApp.Models;
using RiwiMusicApp.Storage;

namespace RiwiMusicApp.Services
{
    public static class ConcertService
    {
        public static void RegisterConcert()
        {
            Ui.Title("Register concert");
            var c = new Concert
            {
                Id = DataStore.NextConcertId(),
                Name = Ui.Read("Name"),
                City = Ui.Read("City"),
                Date = Ui.ReadDate("Date (yyyy-MM-dd)"),
                Capacity = Ui.ReadInt("Capacity"),
                Price = Ui.ReadDecimal("Price per ticket")
            };
            DataStore.Concerts.Add(c);
            Ui.Ok($"Concert saved with Id {c.Id}");
        }

        public static void ListConcerts()
        {
            Ui.Title("Concerts list");
            if (DataStore.Concerts.Count == 0)
            {
                Ui.Warn("No concerts yet");
                Ui.Pause();
                return;
            }
            DataStore.Concerts.Sort((a, b) => a.Date.CompareTo(b.Date));
            foreach (var c in DataStore.Concerts)
            {
                int sold = TicketsSoldFor(c.Id);
                int free = c.Capacity - sold;
                Console.WriteLine($"[{c.Id}] {c.Name} - {c.City} - {c.Date:yyyy-MM-dd} | Cap: {c.Capacity} | Sold: {sold} | Free: {free} | Price: {c.Price:C}");
            }
            Ui.Pause();
        }

        public static void EditConcert()
        {
            Ui.Title("Edit concert");
            int id = Ui.ReadInt("Concert Id");
            var c = DataStore.Concerts.FirstOrDefault(x => x.Id == id);
            if (c == null) { Ui.Warn("Concert not found"); return; }

            Console.WriteLine("Enter = keep current value");
            string? name = Ui.ReadOptional("Name");
            string? city = Ui.ReadOptional("City");
            DateTime? date = Ui.ReadDateOptional("Date (yyyy-MM-dd)");
            int? capacity = Ui.ReadIntOptional("Capacity");
            decimal? price = Ui.ReadDecimalOptional("Price per ticket");

            if (!string.IsNullOrWhiteSpace(name)) c.Name = name;
            if (!string.IsNullOrWhiteSpace(city)) c.City = city;
            if (date.HasValue) c.Date = date.Value;
            if (capacity.HasValue)
            {
                int sold = TicketsSoldFor(c.Id);
                if (capacity.Value < sold) Ui.Warn($"Capacity cannot be less than tickets already sold ({sold})");
                else c.Capacity = capacity.Value;
            }
            if (price.HasValue) c.Price = price.Value;

            Ui.Ok("Concert updated");
        }

        public static void DeleteConcert()
        {
            Ui.Title("Delete concert");
            int id = Ui.ReadInt("Concert Id");
            if (DataStore.Sales.Any(s => s.ConcertId == id))
            {
                Ui.Warn("Cannot delete: there are sales for this concert");
                Ui.Pause();
                return;
            }
            int removed = DataStore.Concerts.RemoveAll(c => c.Id == id);
            Console.WriteLine(removed > 0 ? "Deleted" : "Concert not found");
            Ui.Pause();
        }

        private static int TicketsSoldFor(int concertId)
        {
            int total = 0;
            foreach (var s in DataStore.Sales)
                if (s.ConcertId == concertId) total += s.Quantity;
            return total;
        }
    }
}
