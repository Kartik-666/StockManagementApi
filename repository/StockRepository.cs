using api.Dtos.Stocks;
using api.helpers;
using api.models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDBContext _context;

        public StockRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Stocks>> GetAllAsync(QueryObject query)
        {
            var stocks = _context.Stock
                .Include(s => s.Comments) // ✅ Include related comments
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(query.CompanyName))
                {
                    stocks = stocks.Where(s => s.Company.Contains(query.CompanyName));
                }

            if (!string.IsNullOrWhiteSpace(query.Symbol))
            {
                stocks = stocks.Where(s => s.Symbol.Contains(query.Symbol));
            }
            return await stocks.ToListAsync();
        }

        public async Task<Stocks?> GetByIdAsync(int id)
        {
            return await _context.Stock
                .Include(s => s.Comments) // ✅ Include comments for single stock
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Stocks> CreateAsync(Stocks stockModel)
        {
            await _context.Stock.AddAsync(stockModel);
            await _context.SaveChangesAsync();
            return stockModel;
        }

        public async Task<Stocks?> DeleteAsync(int id)
        {
            var stockModel = await _context.Stock.FirstOrDefaultAsync(x => x.Id == id);
            if (stockModel == null)
            {
                return null;
            }
            _context.Stock.Remove(stockModel);
            await _context.SaveChangesAsync();
            return stockModel;
        }

        public async Task<Stocks?> UpdateAsync(int id, Stocks updatedStock)
        {
            var existingStock = await _context.Stock.FindAsync(id);
            if (existingStock == null) return null;

            existingStock.Symbol = updatedStock.Symbol;
            existingStock.Company = updatedStock.Company;
            existingStock.Purchase = updatedStock.Purchase;
            existingStock.LastDiv = updatedStock.LastDiv;
            existingStock.Industry = updatedStock.Industry;
            existingStock.MarketCap = updatedStock.MarketCap;

            await _context.SaveChangesAsync();
            return existingStock;
        }

        public Task<Stocks?> UpdateAsync(int id, UpdateStockRequestDto stockDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> StockExists(int id)
        {
            throw new NotImplementedException();
        }
    }
}
