using MySqlConnector;

namespace Database
{
    public class Db
    {
        private const string ConnectionString =
            "Server=?;User ID=?;Password=?;Database=?";

        public static async Task<MySqlConnection> CreateConnectionAsync()
        {
            var connection = new MySqlConnection(ConnectionString);
            await connection.OpenAsync();
            return connection; 
        }
    }
}