using MySqlConnector;

namespace _Habit
{
    public class Habit
    {
        public long Id { get; set; }
        public string Nome { get; set; }
        public string Icone { get; set; }
        public string Cor { get; set; }
        public int IdUsuario { get; set; }
        public int IdCategoria { get; set; }
        public int Streak { get; set; }
        public int StreakRecorde { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}