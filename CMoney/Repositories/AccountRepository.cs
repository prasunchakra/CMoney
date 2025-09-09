using Microsoft.EntityFrameworkCore;
using CMoney.Data;
using CMoney.Interfaces;
using CMoney.Models;

namespace CMoney.Repositories;

public class AccountRepository : Repository<Account>, IAccountRepository
{
    public AccountRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Account>> GetByUserIdAsync(string userId)
    {
        return await _dbSet
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.Name)
            .ToListAsync();
    }

    public async Task<Account?> GetByIdAndUserIdAsync(int id, string userId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
    }

    public async Task<decimal> GetTotalBalanceByUserIdAsync(string userId)
    {
        return await _dbSet
            .Where(a => a.UserId == userId && a.IsActive)
            .SumAsync(a => a.Balance);
    }

    public async Task<IEnumerable<Account>> GetActiveAccountsByUserIdAsync(string userId)
    {
        return await _dbSet
            .Where(a => a.UserId == userId && a.IsActive)
            .OrderBy(a => a.Name)
            .ToListAsync();
    }
}
