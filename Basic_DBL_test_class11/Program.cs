using MySql.Data.MySqlClient;

namespace Basic_DBL_test_class11
{
    /// <summary>Demo: inserts, logs in, selects, updates and deletes one customer.</summary>
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // The database classes do not catch exceptions; they only release resources.
            // The errors are handled here, because this is the layer that talks to the user.
            try
            {
                CustomerDB customerDB = new CustomerDB();

                Console.WriteLine("--- Inserting Customer ---");
                // The id is 0 here; InsertAsync replaces it with the id MySQL generates
                Customer customer = new Customer(0, "Tal_New", "tal_new@gmail.com");
                int newId = await customerDB.InsertAsync(customer, "Pass1234");
                Console.WriteLine($"Inserted customer with Id {newId}.");

                Console.WriteLine("\n--- Login: correct password ---");
                PrintLoginResult(await customerDB.LoginAsync("tal_new@gmail.com", "Pass1234"));

                Console.WriteLine("\n--- Login: wrong password ---");
                PrintLoginResult(await customerDB.LoginAsync("tal_new@gmail.com", "pass1234"));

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
            // The specific case must come before the general one
            catch (MySqlException ex) when (ex.Number == 1042)
            {
                Console.WriteLine("Cannot connect to the database. Is the MySQL server running?");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"Database error {ex.Number}: {ex.Message}");
            }
        }

        /// <summary>Prints whether the login succeeded.</summary>
        /// <param name="customer">The result of LoginAsync; null means the login failed.</param>
        static void PrintLoginResult(Customer? customer)
        {
            if (customer != null)
            {
                Console.WriteLine($"Welcome, {customer.Name}!");
            }
            else
            {
                Console.WriteLine("Wrong email or password.");
            }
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
