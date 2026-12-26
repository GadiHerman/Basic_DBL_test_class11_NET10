namespace Basic_DBL_test_class11
{
    /// <summary>
    /// Model class: represents one row of the customers table.
    /// The password is deliberately not part of the model, so it is never kept in the object.
    /// </summary>
    public class Customer
    {
        /// <summary>Primary key; 0 until the customer is saved in the database.</summary>
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public bool IsAdmin { get; set; }

        /// <summary>Creates an empty customer.</summary>
        public Customer() { }

        /// <summary>Creates a customer with the given details.</summary>
        public Customer(int id, string name, string email, bool isAdmin = false)
        {
            Id = id;
            Name = name;
            Email = email;
            IsAdmin = isAdmin;
        }
    }
}
