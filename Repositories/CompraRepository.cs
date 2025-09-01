using LojaGames.Infrastructure;
using LojaGames.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace LojaGames.Repositories
{
    public class CompraRepository
    {
        public int Inserir(Compra compra)
        {
            const string sql = @"
                INSERT INTO Compras (IdCliente, IdJogo, DataCompra, Quantidade)
                VALUES (@IdCliente, @IdJogo, @DataCompra, @Quantidade);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@IdCliente", compra.IdCliente);
            cmd.Parameters.AddWithValue("@IdJogo", compra.IdJogo);
            cmd.Parameters.AddWithValue("@DataCompra", compra.DataCompra);
            cmd.Parameters.AddWithValue("@Quantidade", compra.Quantidade);

            return (int)cmd.ExecuteScalar();
        }

        public List<Compra> ListarPorCliente(int idCliente)
        {
            const string sql = @"
                SELECT IdCompra, IdCliente, IdJogo, DataCompra, Quantidade
                FROM Compras
                WHERE IdCliente = @IdCliente
                ORDER BY DataCompra DESC";

            var lista = new List<Compra>();

            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@IdCliente", idCliente);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Compra
                {
                    Id = reader.GetInt32(0),
                    IdCliente = reader.GetInt32(1),
                    IdJogo = reader.GetInt32(2),
                    DataCompra = reader.GetDateTime(3),
                    Quantidade = reader.GetInt32(4)
                });
            }

            return lista;
        }
    }
}
