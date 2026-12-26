namespace Basic_DBL_test_class11
{
    /// <summary>Demo: inserts, selects, updates and deletes one customer.</summary>
    internal class Program
    {
        static async Task Main(string[] args)
        {
            CustomerDB customerDB = new CustomerDB();

            Console.WriteLine("--- Inserting Customer ---");
            // The id is 0 here; InsertAsync replaces it with the id MySQL generates
            Customer customer = new Customer(0, "Tal_New", "tal_new@gmail.com");
            int newId = await customerDB.InsertAsync(customer, "1234");
            Console.WriteLine($"Inserted customer with Id {newId}.");

            Console.WriteLine("\n--- Selecting All Customers ---");
            PrintCustomers(await customerDB.SelectAllAsync());

            Console.WriteLine("\n--- Updating Customer ---");
            customer.Name = "Tal_Updated";
            customer.Email = "tal_updated@gmail.com";
            int affectedUpdate = await customerDB.UpdateAsync(customer);
            Console.WriteLine($"Updated {affectedUpdate} row(s).");

            Console.WriteLine("\n--- Selecting By Id ---");
            // SelectByIdAsync returns null when the customer does not exist
            Customer? found = await customerDB.SelectByIdAsync(newId);
            if (found != null)
            {
                Console.WriteLine($"Id: {found.Id}, Name: {found.Name}, Email: {found.Email}");
            }

            Console.WriteLine("\n--- Deleting Customer ---");
            int affectedDelete = await customerDB.DeleteAsync(newId);
            Console.WriteLine($"Deleted {affectedDelete} row(s).");
        }

        /// <summary>Prints one line for every customer in the list.</summary>
        static void PrintCustomers(List<Customer> list)
        {
            foreach (Customer c in list)
            {
                Console.WriteLine($"Id: {c.Id}, Name: {c.Name}, Email: {c.Email}");
            }
        }
    }
}
