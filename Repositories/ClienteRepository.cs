using LojaGames.Infrastructure;
using LojaGames.Models;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace LojaGames.Repositories
{
    public class ClienteRepository
    {
        public int Inserir(Cliente cliente)
        {
            const string sql = @"
                INSERT INTO Clientes (Nome, Email)
                VALUES (@Nome, @Email);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Nome", cliente.Nome);
            cmd.Parameters.AddWithValue("@Email", cliente.Email);

            return (int)cmd.ExecuteScalar();
        }

        public Cliente? ObterPorId(int id)
        {
            const string sql = @"
                SELECT IdCliente, Nome, Email
                FROM Clientes
                WHERE IdCliente = @IdCliente";

            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdCliente", id);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            return new Cliente
            {
                Id = reader.GetInt32(0),
                Nome = reader.GetString(1),
                Email = reader.GetString(2)
            };
        }
    }
}
