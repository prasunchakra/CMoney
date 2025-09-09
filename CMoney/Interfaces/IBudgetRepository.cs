using CMoney.Models;

namespace CMoney.Interfaces;

public interface IBudgetRepository : IRepository<Budget>
{
    Task<IEnumerable<Budget>> GetByUserIdAsync(string userId);
    Task<IEnumerable<Budget>> GetActiveBudgetsByUserIdAsync(string userId);
    Task<IEnumerable<Budget>> GetBudgetsByDateRangeAsync(string userId, DateTime startDate, DateTime endDate);
    Task<Budget?> GetByIdAndUserIdAsync(int id, string userId);
}
