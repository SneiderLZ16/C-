using System;
using System.Linq;
using RiwiMusicApp.Models;
using RiwiMusicApp.Storage;

namespace RiwiMusicApp.Services
{
    public static class SaleService
    {
        public static void BuyTickets()
        {
            Ui.Title("Buy tickets");
            int customerId = Ui.ReadInt("Customer Id");
            int concertId  = Ui.ReadInt("Concert Id");
            int qty        = Ui.ReadInt("Quantity");

            var customer = DataStore.Customers.FirstOrDefault(x => x.Id == customerId);
            var concert  = DataStore.Concerts.FirstOrDefault(x => x.Id == concertId);
            if (customer == null) { Ui.Warn("Customer not found"); return; }
            if (concert  == null) { Ui.Warn("Concert not found");  return; }
            if (qty <= 0)         { Ui.Warn("Quantity must be greater than 0"); return; }

            int sold = DataStore.Sales.Where(s => s.ConcertId == concertId).Sum(s => s.Quantity);
            int free = concert.Capacity - sold;
            if (qty > free)
            {
                Ui.Warn($"Not enough tickets. Free: {free}");
                return;
            }

            var sale = new TicketSale
            {
                Id = DataStore.NextSaleId(),
                CustomerId = customerId,
                ConcertId  = concertId,
                Quantity   = qty,
                SoldAt     = DateTime.Now,
                Total      = qty * concert.Price
            };
            DataStore.Sales.Add(sale);
            Ui.Ok($"Sale saved with Id {sale.Id}. Total: {sale.Total:C}");
        }

        public static void ListSales()
        {
            Ui.Title("Sales list");
            if (DataStore.Sales.Count == 0)
            {
                Ui.Warn("No sales yet");
                Ui.Pause();
                return;
            }
            foreach (var s in DataStore.Sales)
            {
                var customer = DataStore.Customers.FirstOrDefault(x => x.Id == s.CustomerId)?.FullName ?? "(unknown)";
                var concert  = DataStore.Concerts.FirstOrDefault(x => x.Id == s.ConcertId)?.Name ?? "(unknown)";
                Console.WriteLine($"[Sale {s.Id}] {customer} -> {concert} | Qty: {s.Quantity} | Date: {s.SoldAt:yyyy-MM-dd HH:mm} | Total: {s.Total:C}");
            }
            Ui.Pause();
        }

        public static void EditSale()
        {
            Ui.Title("Edit sale");
            int id = Ui.ReadInt("Sale Id");
            var s = DataStore.Sales.FirstOrDefault(x => x.Id == id);
            if (s == null) { Ui.Warn("Sale not found"); return; }

            var concert = DataStore.Concerts.First(x => x.Id == s.ConcertId);
            int? qty = Ui.ReadIntOptional($"New quantity (current {s.Quantity})");
            if (!qty.HasValue)     { Ui.Warn("No changes"); return; }
            if (qty.Value <= 0)    { Ui.Warn("Quantity must be greater than 0"); return; }

            int soldWithoutThis = DataStore.Sales.Where(x => x.ConcertId == s.ConcertId && x.Id != s.Id).Sum(x => x.Quantity);
            int free = concert.Capacity - soldWithoutThis;
            if (qty.Value > free)
            {
                Ui.Warn($"Not enough tickets. Free: {free}");
                return;
            }

            s.Quantity = qty.Value;
            s.Total    = qty.Value * concert.Price;
            Ui.Ok("Sale updated");
        }

        public static void DeleteSale()
        {
            Ui.Title("Delete sale");
            int id = Ui.ReadInt("Sale Id");
            int removed = DataStore.Sales.RemoveAll(x => x.Id == id);
            Console.WriteLine(removed > 0 ? "Deleted" : "Sale not found");
            Ui.Pause();
        }
    }
}
