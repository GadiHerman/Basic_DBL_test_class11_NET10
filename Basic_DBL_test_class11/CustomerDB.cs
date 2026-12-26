using MySql.Data.MySqlClient;

namespace Basic_DBL_test_class11
{
    /// <summary>
    /// Data access for the customers table.
    /// SelectAllAsync, SelectByIdAsync and DeleteAsync are inherited from BaseDB.
    /// </summary>
    public class CustomerDB : BaseDB<Customer>
    {
        /// <inheritdoc/>
        protected override string GetTableName()
        {
            return "customers";
        }

        /// <inheritdoc/>
        protected override string GetPrimaryKeyName()
        {
            return "CustomerID";
        }

        /// <inheritdoc/>
        protected override Customer CreateModel(MySqlDataReader reader)
        {
            // Columns are read by name, so their order in the table does not matter
            Customer c = new Customer();
            c.Id = Convert.ToInt32(reader["CustomerID"]);
            c.Name = reader.GetString("Name");
            c.Email = reader.GetString("Email");
            // IsAdmin may be NULL in the database; NULL is treated as "not an admin"
            if (reader["IsAdmin"] == DBNull.Value)
                c.IsAdmin = false;
            else
                c.IsAdmin = Convert.ToBoolean(reader["IsAdmin"]);
            return c;
        }

        /// <summary>Inserts a new customer and stores the new id in customer.Id.</summary>
        /// <param name="customer">The customer to insert; its current Id is ignored.</param>
        /// <param name="customerPassword">
        /// The customer's password. It is stored as plain text for teaching only;
        /// a real application must store a salted hash instead.
        /// </param>
        /// <returns>The id of the new customer.</returns>
        public async Task<int> InsertAsync(Customer customer, string customerPassword)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>();
            fields.Add("Name", customer.Name);
            fields.Add("Email", customer.Email);
            fields.Add("IsAdmin", customer.IsAdmin);
            fields.Add("CustomerPassword", customerPassword);
            customer.Id = await InsertAsync(fields);
            return customer.Id;
        }

        /// <summary>Updates the customer whose id is customer.Id. The password is not changed.</summary>
        /// <param name="customer">The customer with its new details.</param>
        /// <returns>The number of affected rows; 0 if there is no such customer.</returns>
        public async Task<int> UpdateAsync(Customer customer)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>();
            fields.Add("Name", customer.Name);
            fields.Add("Email", customer.Email);
            fields.Add("IsAdmin", customer.IsAdmin);
            return await UpdateAsync(fields, customer.Id);
        }

        /// <summary>Checks an email and password against the customers table.</summary>
        /// <param name="email">The email the user typed.</param>
        /// <param name="customerPassword">The password the user typed.</param>
        /// <returns>The matching customer, or null if the email or password is wrong.</returns>
        public async Task<Customer?> LoginAsync(string email, string customerPassword)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("Email", email);
            parameters.Add("CustomerPassword", customerPassword);
            // By default MySQL ignores upper/lower case when comparing text.
            // COLLATE utf8mb4_0900_bin makes the password comparison exact.
            string sql = $"SELECT * FROM {GetTableName()} WHERE Email = @Email " +
                         "AND CustomerPassword COLLATE utf8mb4_0900_bin = @CustomerPassword";
            List<Customer> list = await SelectAsync(sql, parameters);
            return list.FirstOrDefault();
        }
    }
}
