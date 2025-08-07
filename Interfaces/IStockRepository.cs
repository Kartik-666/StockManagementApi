using api.Dtos.Stocks;
using api.helpers;
using api.models;

namespace api.Repositories
{
    public interface IStockRepository
    {
        Task<List<Stocks>> GetAllAsync(QueryObject query);
        Task<Stocks?> GetByIdAsync(int id);
        Task<Stocks> CreateAsync(Stocks stock);
        Task<Stocks?> UpdateAsync(int id, UpdateStockRequestDto stockDto);
        Task<Stocks?> DeleteAsync(int id);
        Task<bool> StockExists(int id);
    }
}
