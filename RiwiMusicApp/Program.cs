using System;
using System.Collections.Generic;
using System.Globalization;
using RiwiMusicApp.Models;
using RiwiMusicApp.Services;
using RiwiMusicApp.Storage;

namespace RiwiMusicApp
{
    public class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("en-US");
            SeedDemo();

            string[] mainMenu = {
                "1. Concerts",
                "2. Customers",
                "3. Ticket Sales",
                "4. Purchase History",
                "5. Advanced Queries (LINQ)",
                "6. Exit"
            };

            bool exit = false;
            do
            {
                Ui.Title("RIWIMUSIC — SIMPLE CONSOLE APP");
                foreach (var item in mainMenu) Console.WriteLine(item);
                Console.Write("Choose an option: ");
                string? opt = Console.ReadLine();

                try
                {
                    switch (opt)
                    {
                        case "1": MenuConcerts(); break;
                        case "2": MenuCustomers(); break;
                        case "3": MenuSales(); break;
                        case "4": ShowHistoryByCustomer(); break;
                        case "5": MenuQueries(); break;
                        case "6": exit = true; break;
                        default: Ui.Warn("Invalid option"); break;
                    }
                }
                catch (Exception ex)
                {
                    Ui.Error($"Unexpected error: {ex.Message}");
                }
            } while (!exit);

            Console.WriteLine("Bye!");
        }

        // Menus
        static void MenuConcerts()
        {
            bool back = false;
            do
            {
                Ui.Title("Concerts");
                Console.WriteLine("1. Register concert");
                Console.WriteLine("2. List concerts");
                Console.WriteLine("3. Edit concert");
                Console.WriteLine("4. Delete concert");
                Console.WriteLine("5. Back");
                Console.Write("Option: ");
                string? opt = Console.ReadLine();
                try
                {
                    switch (opt)
                    {
                        case "1": ConcertService.RegisterConcert(); break;
                        case "2": ConcertService.ListConcerts(); break;
                        case "3": ConcertService.EditConcert(); break;
                        case "4": ConcertService.DeleteConcert(); break;
                        case "5": back = true; break;
                        default: Ui.Warn("Invalid option"); break;
                    }
                }
                catch (Exception ex)
                {
                    Ui.Error($"Operation failed: {ex.Message}");
                }
            } while (!back);
        }

        static void MenuCustomers()
        {
            bool back = false;
            do
            {
                Ui.Title("Customers");
                Console.WriteLine("1. Register customer");
                Console.WriteLine("2. List customers");
                Console.WriteLine("3. Edit customer");
                Console.WriteLine("4. Delete customer");
                Console.WriteLine("5. Back");
                Console.Write("Option: ");
                string? opt = Console.ReadLine();
                try
                {
                    switch (opt)
                    {
                        case "1": CustomerService.RegisterCustomer(); break;
                        case "2": CustomerService.ListCustomers(); break;
                        case "3": CustomerService.EditCustomer(); break;
                        case "4": CustomerService.DeleteCustomer(); break;
                        case "5": back = true; break;
                        default: Ui.Warn("Invalid option"); break;
                    }
                }
                catch (Exception ex)
                {
                    Ui.Error($"Operation failed: {ex.Message}");
                }
            } while (!back);
        }

        static void MenuSales()
        {
            bool back = false;
            do
            {
                Ui.Title("Ticket Sales");
                Console.WriteLine("1. Buy tickets");
                Console.WriteLine("2. List sales");
                Console.WriteLine("3. Edit sale");
                Console.WriteLine("4. Delete sale");
                Console.WriteLine("5. Back");
                Console.Write("Option: ");
                string? opt = Console.ReadLine();
                try
                {
                    switch (opt)
                    {
                        case "1": SaleService.BuyTickets(); break;
                        case "2": SaleService.ListSales(); break;
                        case "3": SaleService.EditSale(); break;
                        case "4": SaleService.DeleteSale(); break;
                        case "5": back = true; break;
                        default: Ui.Warn("Invalid option"); break;
                    }
                }
                catch (Exception ex)
                {
                    Ui.Error($"Operation failed: {ex.Message}");
                }
            } while (!back);
        }

        static void MenuQueries()
        {
            bool back = false;
            do
            {
                Ui.Title("Advanced Queries (LINQ)");
                Console.WriteLine("1. Concerts by city");
                Console.WriteLine("2. Concerts by date range");
                Console.WriteLine("3. Top-selling concert");
                Console.WriteLine("4. Total revenue for a concert");
                Console.WriteLine("5. Top customer by purchases");
                Console.WriteLine("6. Back");
                Console.Write("Option: ");
                string? opt = Console.ReadLine();
                try
                {
                    switch (opt)
                    {
                        case "1": QueryService.ConcertsByCity(); break;
                        case "2": QueryService.ConcertsByDateRange(); break;
                        case "3": QueryService.TopSellingConcert(); break;
                        case "4": QueryService.RevenueForConcert(); break;
                        case "5": QueryService.TopCustomerByPurchases(); break;
                        case "6": back = true; break;
                        default: Ui.Warn("Invalid option"); break;
                    }
                }
                catch (Exception ex)
                {
                    Ui.Error($"Query failed: {ex.Message}");
                }
            } while (!back);
        }

        static void ShowHistoryByCustomer()
        {
            Ui.Title("Purchase history (by document)");
            string doc = Ui.Read("Customer document");
            var customer = DataStore.Customers.Find(x => x.Document.Equals(doc, StringComparison.OrdinalIgnoreCase));
            if (customer == null) { Ui.Warn("Customer not found"); return; }

            var sales = DataStore.Sales.FindAll(x => x.CustomerId == customer.Id);
            if (sales.Count == 0) { Ui.Warn("This customer has no purchases"); return; }

            decimal total = 0m;
            foreach (var s in sales)
            {
                var concert = DataStore.Concerts.Find(x => x.Id == s.ConcertId);
                Console.WriteLine($"- {concert?.Name} | {concert?.Date:yyyy-MM-dd} | Qty: {s.Quantity} | Total: {s.Total:C}");
                total += s.Total;
            }
            Console.WriteLine($"Total spent: {total:C}");
            Ui.Pause();
        }

        // Demo data
        static void SeedDemo()
        {
            if (DataStore.Concerts.Count > 0) return;

            DataStore.Concerts.AddRange(new List<Concert>
            {
                new Concert { Id = DataStore.NextConcertId(), Name = "RockFest",     City = "Medellín", Date = DateTime.Today.AddDays(10), Capacity = 100, Price = 150000 },
                new Concert { Id = DataStore.NextConcertId(), Name = "Jazz Night",   City = "Bogotá",   Date = DateTime.Today.AddDays(20), Capacity = 80,  Price = 120000 },
                new Concert { Id = DataStore.NextConcertId(), Name = "Electro Party",City = "Cali",     Date = DateTime.Today.AddDays(35), Capacity = 150, Price = 180000 }
            });

            DataStore.Customers.AddRange(new List<Customer>
            {
                new Customer { Id = DataStore.NextCustomerId(), FullName = "Ana Pérez",  Document = "1001", Email = "ana@mail.com" },
                new Customer { Id = DataStore.NextCustomerId(), FullName = "Juan López", Document = "1002", Email = "juan@mail.com" }
            });

            DataStore.Sales.Add(new TicketSale {
                Id = DataStore.NextSaleId(),
                CustomerId = DataStore.Customers[0].Id,
                ConcertId  = DataStore.Concerts[0].Id,
                Quantity   = 2,
                SoldAt     = DateTime.Now,
                Total      = 2 * DataStore.Concerts[0].Price
            });
        }
    }
}
