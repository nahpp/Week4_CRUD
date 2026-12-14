using Microsoft.Data.SqlClient;

namespace Week4_CRUD
{
    public static class DatabaseConnection
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;
              Database=PortugalLibraryDB;
              Integrated Security=True;
              TrustServerCertificate=True;
              Connect Timeout=30;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}