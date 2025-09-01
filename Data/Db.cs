using System.Data.SqlClient;

namespace LojaGames.Infrastructure
{
    public static class Db
    {
        public static string ConnectionString = "Server=localhost\\SQLEXPRESS;Database=LojaDB;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
