using MySql.Data.MySqlClient;

namespace Basic_DBL_test_class11
{
    public abstract class BaseDB<T> : DB
    {
        protected abstract string GetTableName();
        protected abstract string GetPrimaryKeyName();
        protected abstract T CreateModel(MySqlDataReader reader);

        // מבצעת SELECT והופכת כל שורה לאובייקט
        protected async Task<List<T>> SelectAsync(string sql, Dictionary<string, object> parameters)
        {
            List<T> list = new List<T>();
            await using MySqlConnection conn = new MySqlConnection(ConnStr);
            await using MySqlCommand cmd = CreateCommand(sql, conn, parameters);
            await conn.OpenAsync();
            await using MySqlDataReader reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(CreateModel(reader));
            }
            return list;
        }

        public async Task<List<T>> SelectAllAsync()
        {
            string sql = $"SELECT * FROM {GetTableName()} ORDER BY {GetPrimaryKeyName()}";
            return await SelectAsync(sql, new Dictionary<string, object>());
        }

        // מחזירה null אם אין שורה עם המזהה הזה
        public async Task<T?> SelectByIdAsync(int id)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("id", id);
            string sql = $"SELECT * FROM {GetTableName()} WHERE {GetPrimaryKeyName()} = @id";
            List<T> list = await SelectAsync(sql, parameters);
            return list.FirstOrDefault();
        }

        // מחזירה את המזהה החדש
        protected async Task<int> InsertAsync(Dictionary<string, object> fields)
        {
            string columns = string.Join(", ", fields.Keys);
            string values = string.Join(", ", fields.Keys.Select(k => "@" + k));
            string sql = $"INSERT INTO {GetTableName()} ({columns}) VALUES ({values})";
            return await ExecuteAsync(sql, fields, true);
        }

        protected async Task<int> UpdateAsync(Dictionary<string, object> fields, int id)
        {
            string setClause = string.Join(", ", fields.Keys.Select(k => $"{k} = @{k}"));
            string sql = $"UPDATE {GetTableName()} SET {setClause} WHERE {GetPrimaryKeyName()} = @id";
            Dictionary<string, object> parameters = new Dictionary<string, object>(fields);
            parameters.Add("id", id);
            return await ExecuteAsync(sql, parameters);
        }

        public async Task<int> DeleteAsync(int id)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("id", id);
            string sql = $"DELETE FROM {GetTableName()} WHERE {GetPrimaryKeyName()} = @id";
            return await ExecuteAsync(sql, parameters);
        }
    }
}
