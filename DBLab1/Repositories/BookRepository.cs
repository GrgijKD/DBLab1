using System.Data;
using Microsoft.Data.SqlClient;
using DBLab1.Models;
using DBLab1.Repositories;

namespace DBLab1.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly SqlConnection _connection;
        private readonly SqlTransaction _transaction;

        public BookRepository(SqlConnection connection, SqlTransaction transaction)
        {
            _connection = connection;
            _transaction = transaction;
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            using var cmd = _connection.CreateCommand();

            cmd.CommandText = @"
                SELECT 
                    b.BookId, 
                    b.Title, 
                    b.ISBN, 
                    b.Year, 
                    b.PublisherId,
                    p.Name AS Publisher,
                    STRING_AGG(a.FullName, ', ') AS Authors
                FROM Book b
                LEFT JOIN Publisher p ON b.PublisherId = p.PublisherId
                LEFT JOIN BookAuthor ba ON b.BookId = ba.BookId
                LEFT JOIN Author a ON ba.AuthorId = a.AuthorId
                WHERE b.BookId = @Id
                GROUP BY b.BookId, b.Title, b.ISBN, b.Year, b.PublisherId, p.Name
            ";
            cmd.CommandType = CommandType.Text;
            cmd.Transaction = _transaction;
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Book
                {
                    BookId = reader.GetInt32(reader.GetOrdinal("BookId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    ISBN = reader.IsDBNull(reader.GetOrdinal("ISBN")) ? null : reader.GetString(reader.GetOrdinal("ISBN")),
                    Year = reader.IsDBNull(reader.GetOrdinal("Year")) ? null : reader.GetInt32(reader.GetOrdinal("Year")),
                    PublisherId = reader.IsDBNull(reader.GetOrdinal("PublisherId")) ? null : reader.GetInt32(reader.GetOrdinal("PublisherId")),
                    Publisher = reader.IsDBNull(reader.GetOrdinal("Publisher")) ? null : reader.GetString(reader.GetOrdinal("Publisher")),
                    Authors = reader.IsDBNull(reader.GetOrdinal("Authors")) ? null : reader.GetString(reader.GetOrdinal("Authors"))
                };
            }

            return null;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            var books = new List<Book>();
            using var cmd = _connection.CreateCommand();

            cmd.CommandText = @"
                SELECT 
                    b.BookId, 
                    b.Title, 
                    b.ISBN, 
                    b.Year, 
                    b.PublisherId,
                    p.Name AS Publisher,
                    STRING_AGG(a.FullName, ', ') AS Authors
                FROM Book b
                LEFT JOIN Publisher p ON b.PublisherId = p.PublisherId
                LEFT JOIN BookAuthor ba ON b.BookId = ba.BookId
                LEFT JOIN Author a ON ba.AuthorId = a.AuthorId
                GROUP BY b.BookId, b.Title, b.ISBN, b.Year, b.PublisherId, p.Name
            ";
            cmd.CommandType = CommandType.Text;
            cmd.Transaction = _transaction;

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                books.Add(new Book
                {
                    BookId = reader.GetInt32(reader.GetOrdinal("BookId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    ISBN = reader.IsDBNull(reader.GetOrdinal("ISBN")) ? null : reader.GetString(reader.GetOrdinal("ISBN")),
                    Year = reader.IsDBNull(reader.GetOrdinal("Year")) ? null : reader.GetInt32(reader.GetOrdinal("Year")),
                    PublisherId = reader.IsDBNull(reader.GetOrdinal("PublisherId")) ? null : reader.GetInt32(reader.GetOrdinal("PublisherId")),
                    Publisher = reader.IsDBNull(reader.GetOrdinal("Publisher")) ? null : reader.GetString(reader.GetOrdinal("Publisher")),
                    Authors = reader.IsDBNull(reader.GetOrdinal("Authors")) ? null : reader.GetString(reader.GetOrdinal("Authors"))
                });
            }
            return books;
        }

        public async Task AddAsync(Book entity)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "sp_AddBook";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Transaction = _transaction;

            cmd.Parameters.AddWithValue("@Title", entity.Title);
            cmd.Parameters.AddWithValue("@ISBN", (object?)entity.ISBN ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Year", (object?)entity.Year ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PublisherId", (object?)entity.PublisherId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ModifiedBy", "System");

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task UpdateAsync(Book entity)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "sp_UpdateBook";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Transaction = _transaction;

            cmd.Parameters.AddWithValue("@BookId", entity.BookId);
            cmd.Parameters.AddWithValue("@Title", entity.Title);
            cmd.Parameters.AddWithValue("@ISBN", (object?)entity.ISBN ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Year", (object?)entity.Year ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PublisherId", (object?)entity.PublisherId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ModifiedBy", "System");

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = "sp_DeleteBookSoft";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Transaction = _transaction;

            cmd.Parameters.AddWithValue("@BookId", id);
            cmd.Parameters.AddWithValue("@ModifiedBy", "System");

            await cmd.ExecuteNonQueryAsync();
        }
    }
}