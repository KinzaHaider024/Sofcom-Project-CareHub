using Microsoft.Data.SqlClient;

namespace CareHub.Data
{
    public class DatabaseHelper
    {
        private readonly IConfiguration _configuration;

        public DatabaseHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SqlConnection GetConnection()
        {
            string connectionString =
                _configuration.GetConnectionString("CareHubDb")!;

            return new SqlConnection(connectionString);
        }
    }
}