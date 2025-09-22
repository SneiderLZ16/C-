using System;
using System.Linq;
using RiwiMusicApp.Models;
using RiwiMusicApp.Storage;

namespace RiwiMusicApp.Services
{
    public static class CustomerService
    {
        public static void RegisterCustomer()
        {
            Ui.Title("Register customer");
            var cu = new Customer
            {
                Id = DataStore.NextCustomerId(),
                FullName = Ui.Read("Full name"),
                Document = Ui.Read("Document"),
                Email = Ui.Read("Email")
            };
            DataStore.Customers.Add(cu);
            Ui.Ok($"Customer saved with Id {cu.Id}");
        }

        public static void ListCustomers()
        {
            Ui.Title("Customers list");
            if (DataStore.Customers.Count == 0)
            {
                Ui.Warn("No customers yet");
                Ui.Pause();
                return;
            }
            foreach (var cu in DataStore.Customers)
            {
                int purchases = DataStore.Sales.Count(s => s.CustomerId == cu.Id);
                Console.WriteLine($"[{cu.Id}] {cu.FullName} | Doc: {cu.Document} | Email: {cu.Email} | Purchases: {purchases}");
            }
            Ui.Pause();
        }

        public static void EditCustomer()
        {
            Ui.Title("Edit customer");
            int id = Ui.ReadInt("Customer Id");
            var cu = DataStore.Customers.FirstOrDefault(x => x.Id == id);
            if (cu == null) { Ui.Warn("Customer not found"); return; }

            Console.WriteLine("Enter = keep current value");
            string? name = Ui.ReadOptional("Full name");
            string? doc = Ui.ReadOptional("Document");
            string? email = Ui.ReadOptional("Email");

            if (!string.IsNullOrWhiteSpace(name)) cu.FullName = name;
            if (!string.IsNullOrWhiteSpace(doc)) cu.Document = doc;
            if (!string.IsNullOrWhiteSpace(email)) cu.Email = email;

            Ui.Ok("Customer updated");
        }

        public static void DeleteCustomer()
        {
            Ui.Title("Delete customer");
            int id = Ui.ReadInt("Customer Id");
            if (DataStore.Sales.Any(s => s.CustomerId == id))
            {
                Ui.Warn("Cannot delete: this customer has purchases");
                Ui.Pause();
                return;
            }
            int removed = DataStore.Customers.RemoveAll(c => c.Id == id);
            Console.WriteLine(removed > 0 ? "Deleted" : "Customer not found");
            Ui.Pause();
        }
    }
}
