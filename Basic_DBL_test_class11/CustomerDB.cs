using MySql.Data.MySqlClient;

namespace Basic_DBL_test_class11
{
    public class CustomerDB : BaseDB<Customer>
    {
        protected override string GetTableName()
        {
            return "customers";
        }

        protected override string GetPrimaryKeyName()
        {
            return "CustomerID";
        }

        protected override Customer CreateModel(MySqlDataReader reader)
        {
            Customer c = new Customer();
            c.Id = Convert.ToInt32(reader["CustomerID"]);
            c.Name = reader.GetString("Name");
            c.Email = reader.GetString("Email");
            // IsAdmin יכול להיות NULL במסד, ואז הלקוח אינו מנהל
            c.IsAdmin = reader["IsAdmin"] != DBNull.Value && Convert.ToBoolean(reader["IsAdmin"]);
            return c;
        }

        // מעדכנת את customer.Id ומחזירה את המזהה החדש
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

        public async Task<int> UpdateAsync(Customer customer)
        {
            Dictionary<string, object> fields = new Dictionary<string, object>();
            fields.Add("Name", customer.Name);
            fields.Add("Email", customer.Email);
            fields.Add("IsAdmin", customer.IsAdmin);
            return await UpdateAsync(fields, customer.Id);
        }
    }
}
