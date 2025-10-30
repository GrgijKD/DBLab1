using DBLab1.Models;

namespace DBLab1.Repositories
{
    public interface IReaderRepository : IRepository<Reader>
    {
        Task<decimal> GetTotalFinesAsync(int readerId);
    }
}
