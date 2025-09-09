using Microsoft.EntityFrameworkCore;
using CMoney.Data;
using CMoney.Interfaces;
using CMoney.Models;

namespace CMoney.Repositories;

public class TransactionRepository : Repository<Transaction>, ITransactionRepository
{
    public TransactionRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Transaction>> GetByUserIdAsync(string userId)
    {
        return await _dbSet
            .Where(t => t.UserId == userId)
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Include(t => t.TransferAccount)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId)
    {
        return await _dbSet
            .Where(t => t.AccountId == accountId)
            .Include(t => t.Category)
            .Include(t => t.TransferAccount)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetByCategoryIdAsync(int categoryId)
    {
        return await _dbSet
            .Where(t => t.CategoryId == categoryId)
            .Include(t => t.Account)
            .Include(t => t.TransferAccount)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(t => t.Date >= startDate && t.Date <= endDate)
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Include(t => t.TransferAccount)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetByUserIdAndDateRangeAsync(string userId, DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(t => t.UserId == userId && t.Date >= startDate && t.Date <= endDate)
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Include(t => t.TransferAccount)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalIncomeByUserIdAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _dbSet.Where(t => t.UserId == userId && t.Type == TransactionType.Income);
        
        if (startDate.HasValue)
            query = query.Where(t => t.Date >= startDate.Value);
            
        if (endDate.HasValue)
            query = query.Where(t => t.Date <= endDate.Value);
            
        return await query.SumAsync(t => t.Amount);
    }

    public async Task<decimal> GetTotalExpensesByUserIdAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _dbSet.Where(t => t.UserId == userId && t.Type == TransactionType.Expense);
        
        if (startDate.HasValue)
            query = query.Where(t => t.Date >= startDate.Value);
            
        if (endDate.HasValue)
            query = query.Where(t => t.Date <= endDate.Value);
            
        return await query.SumAsync(t => t.Amount);
    }

    public async Task<IEnumerable<Transaction>> GetRecentTransactionsAsync(string userId, int count = 10)
    {
        return await _dbSet
            .Where(t => t.UserId == userId)
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Include(t => t.TransferAccount)
            .OrderByDescending(t => t.Date)
            .Take(count)
            .ToListAsync();
    }
}
