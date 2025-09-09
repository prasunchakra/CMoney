using CMoney.Models;

namespace CMoney.Services;

public interface IFinanceService
{
    Task<decimal> GetTotalBalanceAsync(string userId);
    Task<decimal> GetMonthlyIncomeAsync(string userId, DateTime month);
    Task<decimal> GetMonthlyExpensesAsync(string userId, DateTime month);
    Task<decimal> GetNetWorthAsync(string userId);
    Task<IEnumerable<Transaction>> GetRecentTransactionsAsync(string userId, int count = 10);
    Task<Dictionary<string, decimal>> GetExpensesByCategoryAsync(string userId, DateTime startDate, DateTime endDate);
    Task<Dictionary<string, decimal>> GetIncomeByCategoryAsync(string userId, DateTime startDate, DateTime endDate);
    Task<IEnumerable<Budget>> GetActiveBudgetsAsync(string userId);
    Task<decimal> GetBudgetProgressAsync(int budgetId);
    Task<decimal> GetTotalIncomeByUserIdAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);
    Task<decimal> GetTotalExpensesByUserIdAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);
    Task<IEnumerable<Transaction>> GetTransactionsByDateRangeAsync(string userId, DateTime startDate, DateTime endDate);
}
