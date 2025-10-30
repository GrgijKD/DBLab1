using System.Data;
using Microsoft.Data.SqlClient;
using DBLab1.Models;
using DBLab1.Repositories;

namespace DBLab1.Repositories
{
    public class ReaderRepository : IReaderRepository
    {
        private readonly SqlConnection _connection;
        private readonly SqlTransaction _transaction;

        public ReaderRepository(SqlConnection connection, SqlTransaction transaction)
        {
            _connection = connection;
            _transaction = transaction;
        }

        public async Task<decimal> GetTotalFinesAsync(int readerId)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT dbo.fn_GetTotalFines(@ReaderId)";
            cmd.CommandType = CommandType.Text;
            cmd.Transaction = _transaction;

            cmd.Parameters.AddWithValue("@ReaderId", readerId);

            var result = await cmd.ExecuteScalarAsync();
            return result != DBNull.Value ? Convert.ToDecimal(result) : 0m;
        }

        public async Task<IEnumerable<Reader>> GetAllAsync()
        {
            var readers = new List<Reader>();
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT ReaderId, FullName FROM Reader WHERE IsDeleted = 0";
            cmd.CommandType = CommandType.Text;
            cmd.Transaction = _transaction;

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                readers.Add(new Reader
                {
                    ReaderId = reader.GetInt32(reader.GetOrdinal("ReaderId")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName"))
                });
            }
            return readers;
        }

        public async Task<Reader> GetByIdAsync(int id)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT ReaderId, FullName FROM Reader WHERE ReaderId = @Id AND IsDeleted = 0";
            cmd.CommandType = CommandType.Text;
            cmd.Transaction = _transaction;
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Reader
                {
                    ReaderId = reader.GetInt32(reader.GetOrdinal("ReaderId")),
                    FullName = reader.GetString(reader.GetOrdinal("FullName"))
                };
            }
            return null;
        }

        public async Task AddAsync(Reader entity)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "sp_AddReader";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Transaction = _transaction;

            cmd.Parameters.AddWithValue("@FullName", entity.FullName);
            cmd.Parameters.AddWithValue("@ModifiedBy", "System");

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task UpdateAsync(Reader entity)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "sp_UpdateReader";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Transaction = _transaction;

            cmd.Parameters.AddWithValue("@ReaderId", entity.ReaderId);
            cmd.Parameters.AddWithValue("@FullName", entity.FullName);
            cmd.Parameters.AddWithValue("@ModifiedBy", "System");

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "sp_DeleteReaderSoft";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Transaction = _transaction;

            cmd.Parameters.AddWithValue("@ReaderId", id);
            cmd.Parameters.AddWithValue("@ModifiedBy", "System");

            await cmd.ExecuteNonQueryAsync();
        }
    }
}