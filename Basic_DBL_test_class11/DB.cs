using MySql.Data.MySqlClient;

namespace Basic_DBL_test_class11
{
    /// <summary>
    /// Lowest layer of the data access code: knows how to connect to MySQL
    /// and how to run a command. It knows nothing about specific tables.
    /// </summary>
    public abstract class DB
    {
        /// <summary>Connection details of the local teaching database.</summary>
        protected const string ConnStr = @"server=localhost;
                                           user id=root;
                                           password=1234;
                                           database=mystore";

        /// <summary>
        /// Creates a command and adds all of its parameters.
        /// Values are sent separately from the SQL text, which prevents SQL injection.
        /// </summary>
        /// <param name="sql">SQL text containing placeholders such as @Name.</param>
        /// <param name="conn">The connection the command will run on.</param>
        /// <param name="parameters">Parameter names (without the @) and their values.</param>
        /// <returns>A command that is ready to be executed.</returns>
        protected MySqlCommand CreateCommand(string sql, MySqlConnection conn, Dictionary<string, object> parameters)
        {
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            foreach (var p in parameters)
            {
                cmd.Parameters.AddWithValue("@" + p.Key, p.Value);
            }
            return cmd;
        }

        /// <summary>Runs a command that changes data: INSERT, UPDATE or DELETE.</summary>
        /// <param name="sql">The SQL text to run.</param>
        /// <param name="parameters">Parameter names (without the @) and their values.</param>
        /// <param name="returnNewId">Pass true for an INSERT, to get the new id back.</param>
        /// <returns>The new id if returnNewId is true; otherwise the number of affected rows.</returns>
        protected async Task<int> ExecuteAsync(string sql, Dictionary<string, object> parameters, bool returnNewId = false)
        {
            // "await using" closes the connection when the method ends, even if an exception is thrown
            await using MySqlConnection conn = new MySqlConnection(ConnStr);
            await using MySqlCommand cmd = CreateCommand(sql, conn, parameters);
            await conn.OpenAsync();
            int affectedRows = await cmd.ExecuteNonQueryAsync();
            // LastInsertedId is the AUTO_INCREMENT value MySQL generated for the new row
            return returnNewId ? (int)cmd.LastInsertedId : affectedRows;
        }
    }
}
