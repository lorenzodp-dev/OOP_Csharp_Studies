using MySqlConnector;

namespace Database 
{
    public class Db 
    {
        public async static void CreateConnection() 
        {
            try
            {
                await using var connection = new MySqlConnection("Server=localhost;User ID=root;Password=2204;Database=copa2026");
                await connection.OpenAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro! Detalhes: {ex.Message}");
            }
        }
    }
}