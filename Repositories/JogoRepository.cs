using LojaGames.Infrastructure;
using LojaGames.Models;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace LojaGames.Repositories
{
    public class JogoRepository
    {
        public int Inserir(Jogo jogo)
        {
            const string sql = @"
                INSERT INTO Jogos (Nome, Plataforma, Preco)
                VALUES (@Nome, @Plataforma, @Preco);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Nome", jogo.Nome);
            cmd.Parameters.AddWithValue("@Plataforma", jogo.Plataforma);
            cmd.Parameters.AddWithValue("@Preco", jogo.Preco);

            return (int)cmd.ExecuteScalar();
        }

        public List<Jogo> ListarMaisVendidos()
        {
            const string sql = @"
                SELECT j.IdJogo, j.Nome, j.Plataforma, j.Preco, SUM(c.Quantidade) AS TotalVendido
                FROM Jogos j
                INNER JOIN Compras c ON j.IdJogo = c.IdJogo
                GROUP BY j.IdJogo, j.Nome, j.Plataforma, j.Preco
                ORDER BY TotalVendido DESC";

            var lista = new List<Jogo>();

            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Jogo
                {
                    Id = reader.GetInt32(0),
                    Nome = reader.GetString(1),
                    Plataforma = reader.GetString(2),
                    Preco = reader.GetDecimal(3)
                });
            }

            return lista;
        }
    }
}
