using CMoney.Models;

namespace CMoney.Interfaces;

public interface ITransactionRepository : IRepository<Transaction>
{
    Task<IEnumerable<Transaction>> GetByUserIdAsync(string userId);
    Task<IEnumerable<Transaction>> GetByAccountIdAsync(int accountId);
    Task<IEnumerable<Transaction>> GetByCategoryIdAsync(int categoryId);
    Task<IEnumerable<Transaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<Transaction>> GetByUserIdAndDateRangeAsync(string userId, DateTime startDate, DateTime endDate);
    Task<decimal> GetTotalIncomeByUserIdAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);
    Task<decimal> GetTotalExpensesByUserIdAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);
    Task<IEnumerable<Transaction>> GetRecentTransactionsAsync(string userId, int count = 10);
}
