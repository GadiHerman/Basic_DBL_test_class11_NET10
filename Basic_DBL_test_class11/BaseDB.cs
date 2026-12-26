using MySql.Data.MySqlClient;

namespace Basic_DBL_test_class11
{
    /// <summary>
    /// Generic SELECT, INSERT, UPDATE and DELETE operations for one table.
    /// To support a new table, inherit from this class and implement its three abstract methods.
    /// </summary>
    /// <typeparam name="T">The model class that represents one row of the table.</typeparam>
    public abstract class BaseDB<T> : DB
    {
        /// <summary>Returns the name of the table in the database.</summary>
        protected abstract string GetTableName();

        /// <summary>Returns the name of the primary key column.</summary>
        protected abstract string GetPrimaryKeyName();

        /// <summary>Builds one object from the row the reader currently points to.</summary>
        /// <param name="reader">An open reader positioned on a row.</param>
        protected abstract T CreateModel(MySqlDataReader reader);

        /// <summary>Runs a SELECT and converts every row to an object.</summary>
        /// <param name="sql">The SELECT text to run.</param>
        /// <param name="parameters">Parameter names (without the @) and their values.</param>
        /// <returns>A list of objects; an empty list if no rows were found.</returns>
        protected async Task<List<T>> SelectAsync(string sql, Dictionary<string, object> parameters)
        {
            List<T> list = new List<T>();
            // The reader, command and connection are all closed automatically when the method ends
            await using MySqlConnection conn = new MySqlConnection(ConnStr);
            await using MySqlCommand cmd = CreateCommand(sql, conn, parameters);
            await conn.OpenAsync();
            await using MySqlDataReader reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
            // ReadAsync moves to the next row and returns false when there are no more rows
            while (await reader.ReadAsync())
            {
                list.Add(CreateModel(reader));
            }
            return list;
        }

        /// <summary>Returns all the rows of the table, ordered by primary key.</summary>
        public async Task<List<T>> SelectAllAsync()
        {
            string sql = $"SELECT * FROM {GetTableName()} ORDER BY {GetPrimaryKeyName()}";
            return await SelectAsync(sql, new Dictionary<string, object>());
        }

        /// <summary>Finds a single row by its primary key.</summary>
        /// <param name="id">The primary key value to look for.</param>
        /// <returns>The matching object, or null if there is no such row.</returns>
        public async Task<T?> SelectByIdAsync(int id)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("id", id);
            string sql = $"SELECT * FROM {GetTableName()} WHERE {GetPrimaryKeyName()} = @id";
            List<T> list = await SelectAsync(sql, parameters);
            return list.FirstOrDefault();
        }

        /// <summary>Inserts a new row.</summary>
        /// <param name="fields">Column names and the values to store in them.</param>
        /// <returns>The id of the new row.</returns>
        protected async Task<int> InsertAsync(Dictionary<string, object> fields)
        {
            // Example: columns = "Name, Email"   values = "@Name, @Email"
            string columns = string.Join(", ", fields.Keys);
            string values = string.Join(", ", fields.Keys.Select(k => "@" + k));
            string sql = $"INSERT INTO {GetTableName()} ({columns}) VALUES ({values})";
            return await ExecuteAsync(sql, fields, true);
        }

        /// <summary>Updates the row that has the given primary key.</summary>
        /// <param name="fields">The columns to change and their new values.</param>
        /// <param name="id">The primary key of the row to update.</param>
        /// <returns>The number of affected rows; 0 if there is no such row.</returns>
        protected async Task<int> UpdateAsync(Dictionary<string, object> fields, int id)
        {
            // Example: setClause = "Name = @Name, Email = @Email"
            string setClause = string.Join(", ", fields.Keys.Select(k => $"{k} = @{k}"));
            string sql = $"UPDATE {GetTableName()} SET {setClause} WHERE {GetPrimaryKeyName()} = @id";
            // Copy the dictionary so that adding the id does not change the caller's dictionary
            Dictionary<string, object> parameters = new Dictionary<string, object>(fields);
            parameters.Add("id", id);
            return await ExecuteAsync(sql, parameters);
        }

        /// <summary>Deletes the row that has the given primary key.</summary>
        /// <param name="id">The primary key of the row to delete.</param>
        /// <returns>The number of deleted rows; 0 if there is no such row.</returns>
        public async Task<int> DeleteAsync(int id)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("id", id);
            string sql = $"DELETE FROM {GetTableName()} WHERE {GetPrimaryKeyName()} = @id";
            return await ExecuteAsync(sql, parameters);
        }
    }
}
