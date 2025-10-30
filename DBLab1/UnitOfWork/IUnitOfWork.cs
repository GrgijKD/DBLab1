using DBLab1.Repositories;

namespace DBLab1.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IBookRepository Books { get; }
        IReaderRepository Readers { get; }
        Task<int> CommitAsync();
    }
}
