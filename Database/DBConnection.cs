using System.Data.SqlClient;

namespace CourierManagementSystem.Database
{
    public class DBConnection
    {
        private string connectionString =
            @"Server=DESKTOP-R9QQ598;Database=ParcelDB;Trusted_Connection=True;";
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
