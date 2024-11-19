using System.Data.SqlClient;

namespace ConversorBeneficios.Context
{
    public class DapperContext
    {
        private readonly string? _connectionString;
        public DapperContext()
        {
            _connectionString = (System.Environment.GetEnvironmentVariable("DB_CONNECTION") ?? throw new System.InvalidOperationException("Configure DB_CONNECTION."));
        }

        public SqlConnection CreateConnection()
        => new(_connectionString);
    }
}
