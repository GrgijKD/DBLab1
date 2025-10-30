using Microsoft.Data.SqlClient;
using DBLab1.Data;
using DBLab1.Repositories;

namespace DBLab1.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SqlDbContext _dbContext;
        private readonly SqlTransaction _transaction;

        public IBookRepository Books { get; }
        public IReaderRepository Readers { get; }

        public UnitOfWork(SqlDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _transaction = _dbContext.Connection.BeginTransaction();

            Books = new BookRepository(_dbContext.Connection, _transaction);
            Readers = new ReaderRepository(_dbContext.Connection, _transaction);
        }

        public async Task<int> CommitAsync()
        {
            try
            {
                await _transaction.CommitAsync();
                return 1;
            }
            catch
            {
                await _transaction.RollbackAsync();
                throw;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _dbContext?.Dispose();
        }
    }
}