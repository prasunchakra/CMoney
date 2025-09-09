using Microsoft.EntityFrameworkCore;
using CMoney.Data;
using CMoney.Interfaces;
using CMoney.Models;

namespace CMoney.Repositories;

public class BudgetRepository : Repository<Budget>, IBudgetRepository
{
    public BudgetRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Budget>> GetByUserIdAsync(string userId)
    {
        return await _dbSet
            .Where(b => b.UserId == userId)
            .Include(b => b.Category)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Budget>> GetActiveBudgetsByUserIdAsync(string userId)
    {
        return await _dbSet
            .Where(b => b.UserId == userId && b.IsActive)
            .Include(b => b.Category)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Budget>> GetBudgetsByDateRangeAsync(string userId, DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(b => b.UserId == userId && 
                       ((b.StartDate <= endDate && b.EndDate >= startDate)))
            .Include(b => b.Category)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<Budget?> GetByIdAndUserIdAsync(int id, string userId)
    {
        return await _dbSet
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
    }
}
