using System.Data;
using Microsoft.Data.SqlClient;

namespace DBLab1.Data
{
    public class SqlDbContext : IDisposable
    {
        private readonly string _connectionString;
        private SqlConnection _connection;

        public SqlConnection Connection => _connection;

        public SqlDbContext(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("ConnectionString не може бути null або пустим.", nameof(connectionString));

            _connectionString = connectionString;
            _connection = new SqlConnection(_connectionString);
            _connection.Open();
        }

        public void Dispose()
        {
            if (_connection != null)
            {
                if (_connection.State != ConnectionState.Closed)
                    _connection.Close();

                _connection.Dispose();
                _connection = null;
            }
        }
    }
}