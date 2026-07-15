using MySqlConnector;
using _Habit;

namespace _User
{
    public class User
    {
        public long Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }

        private string connectionString = "Server=localhost;Database=habitdisc_db;Uid=root;Pwd=sua_senha;";

        // CREATE - Criar um novo hábito

        public void CriarHabito(string nome, string icone, string cor, int idCategoria)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connectionString);
                conn.Open();

                string sql = @"
                    INSERT INTO habitos (nome, icone, cor, id_categoria, id_usuario, criado_em)
                    VALUES (@nome, @icone, @cor, @idCategoria, @idUsuario, NOW())
                ";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nome", nome);
                cmd.Parameters.AddWithValue("@icone", icone);
                cmd.Parameters.AddWithValue("@cor", cor);
                cmd.Parameters.AddWithValue("@idCategoria", idCategoria);
                cmd.Parameters.AddWithValue("@idUsuario", this.Id);

                cmd.ExecuteNonQuery();
                conn.Close();

                Console.WriteLine("Hábito criado com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar hábito: " + ex.Message);
            }
        }

        // READ - Listar todos os hábitos deste usuário

        public List<Habit> ListarHabitos()
        {
            List<Habit> habitos = new List<Habit>();

            try
            {
                MySqlConnection conn = new MySqlConnection(connectionString);
                conn.Open();

                string sql = @"
                    SELECT id, nome, icone, cor, id_categoria, id_usuario, streak_atual, streak_recorde, criado_em
                    FROM habitos
                    WHERE id_usuario = @idUsuario AND deletado_em IS NULL
                    ORDER BY criado_em DESC
                ";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idUsuario", this.Id);

                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Habit habito = new Habit
                    {
                        Id = reader.GetInt64("id"),
                        Nome = reader.GetString("nome"),
                        Icone = reader.GetString("icone"),
                        Cor = reader.GetString("cor"),
                        IdCategoria = reader.GetInt32("id_categoria"),
                        IdUsuario = reader.GetInt32("id_usuario"),
                        Streak = reader.GetInt32("streak_atual"),
                        StreakRecorde = reader.GetInt32("streak_recorde"),
                        CriadoEm = reader.GetDateTime("criado_em")
                    };

                    habitos.Add(habito);
                }

                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao listar hábitos: " + ex.Message);
            }

            return habitos;
        }

        // READ - Pegar um hábito específico

        public Habit ObterHabito(long idHabito)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connectionString);
                conn.Open();

                string sql = @"
                    SELECT id, nome, icone, cor, id_categoria, id_usuario, streak_atual, streak_recorde, criado_em
                    FROM habitos
                    WHERE id = @idHabito AND id_usuario = @idUsuario AND deletado_em IS NULL
                ";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idHabito", idHabito);
                cmd.Parameters.AddWithValue("@idUsuario", this.Id);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Habit habito = new Habit
                    {
                        Id = reader.GetInt64("id"),
                        Nome = reader.GetString("nome"),
                        Icone = reader.GetString("icone"),
                        Cor = reader.GetString("cor"),
                        IdCategoria = reader.GetInt32("id_categoria"),
                        IdUsuario = reader.GetInt32("id_usuario"),
                        Streak = reader.GetInt32("streak_atual"),
                        StreakRecorde = reader.GetInt32("streak_recorde"),
                        CriadoEm = reader.GetDateTime("criado_em")
                    };

                    reader.Close();
                    conn.Close();
                    return habito;
                }

                reader.Close();
                conn.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao obter hábito: " + ex.Message);
            }

            return null;
        }

        // UPDATE - Editar um hábito

        public void EditarHabito(long idHabito, string novoNome, string novoIcone, string novaCor)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connectionString);
                conn.Open();

                string sql = @"
                    UPDATE habitos
                    SET nome = @nome, icone = @icone, cor = @cor
                    WHERE id = @idHabito AND id_usuario = @idUsuario
                ";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idHabito", idHabito);
                cmd.Parameters.AddWithValue("@idUsuario", this.Id);
                cmd.Parameters.AddWithValue("@nome", novoNome);
                cmd.Parameters.AddWithValue("@icone", novoIcone);
                cmd.Parameters.AddWithValue("@cor", novaCor);

                cmd.ExecuteNonQuery();
                conn.Close();

                Console.WriteLine("Hábito editado com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao editar hábito: " + ex.Message);
            }
        }

        // DELETE - Deletar (soft-delete) um hábito

        public void DeletarHabito(long idHabito)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connectionString);
                conn.Open();

                string sql = @"
                    UPDATE habitos
                    SET deletado_em = NOW()
                    WHERE id = @idHabito AND id_usuario = @idUsuario
                ";

                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@idHabito", idHabito);
                cmd.Parameters.AddWithValue("@idUsuario", this.Id);

                cmd.ExecuteNonQuery();
                conn.Close();

                Console.WriteLine("Hábito deletado com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao deletar hábito: " + ex.Message);
            }
        }

        // STREAK - Registrar check-in e atualizar streak

        public void RegistrarCheckinStreak(long idHabito, DateTime data)
        {
            try
            {
                MySqlConnection conn = new MySqlConnection(connectionString);
                conn.Open();

                // Fazer o check-in (toggle)
                string sqlCheckin = @"
                    INSERT INTO checkins (id_habito, data, concluido)
                    VALUES (@idHabito, @data, TRUE)
                    ON DUPLICATE KEY UPDATE
                        concluido = NOT concluido
                ";

                MySqlCommand cmdCheckin = new MySqlCommand(sqlCheckin, conn);
                cmdCheckin.Parameters.AddWithValue("@idHabito", idHabito);
                cmdCheckin.Parameters.AddWithValue("@data", data.Date);

                cmdCheckin.ExecuteNonQuery();

                // Atualizar streak
                string sqlStreak = @"
                    UPDATE habitos
                    SET streak_atual = (
                        SELECT COUNT(*) FROM checkins
                        WHERE id_habito = @idHabito AND concluido = TRUE
                    ),
                    streak_recorde = GREATEST(
                        streak_recorde,
                        (SELECT COUNT(*) FROM checkins WHERE id_habito = @idHabito AND concluido = TRUE)
                    )
                    WHERE id = @idHabito
                ";

                MySqlCommand cmdStreak = new MySqlCommand(sqlStreak, conn);
                cmdStreak.Parameters.AddWithValue("@idHabito", idHabito);

                cmdStreak.ExecuteNonQuery();
                conn.Close();

                Console.WriteLine("Check-in registrado! Streak atualizado.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao registrar streak: " + ex.Message);
            }
        }
    }
}