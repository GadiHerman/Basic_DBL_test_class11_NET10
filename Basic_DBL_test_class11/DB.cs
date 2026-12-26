using MySql.Data.MySqlClient;

namespace Basic_DBL_test_class11
{
    public abstract class DB
    {
        protected const string ConnStr = @"server=localhost;
                                           user id=root;
                                           password=1234;
                                           database=mystore";

        // יוצרת פקודה ומוסיפה לה את כל הפרמטרים
        protected MySqlCommand CreateCommand(string sql, MySqlConnection conn, Dictionary<string, object> parameters)
        {
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            foreach (var p in parameters)
            {
                cmd.Parameters.AddWithValue("@" + p.Key, p.Value);
            }
            return cmd;
        }

        // מבצעת INSERT / UPDATE / DELETE
        // מחזירה את מספר השורות שהושפעו, או את המזהה החדש אם returnNewId הוא true
        protected async Task<int> ExecuteAsync(string sql, Dictionary<string, object> parameters, bool returnNewId = false)
        {
            await using MySqlConnection conn = new MySqlConnection(ConnStr);
            await using MySqlCommand cmd = CreateCommand(sql, conn, parameters);
            await conn.OpenAsync();
            int affectedRows = await cmd.ExecuteNonQueryAsync();
            return returnNewId ? (int)cmd.LastInsertedId : affectedRows;
        }
    }
}
