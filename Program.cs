using Database;

namespace Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Db.CreateConnection();

            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
            
            
        }
    }
}