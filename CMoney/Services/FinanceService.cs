using CMoney.Interfaces;
using CMoney.Models;

namespace CMoney.Services;

public class FinanceService : IFinanceService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IBudgetRepository _budgetRepository;

    public FinanceService(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        IBudgetRepository budgetRepository)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _budgetRepository = budgetRepository;
    }

    public async Task<decimal> GetTotalBalanceAsync(string userId)
    {
        return await _accountRepository.GetTotalBalanceByUserIdAsync(userId);
    }

    public async Task<decimal> GetMonthlyIncomeAsync(string userId, DateTime month)
    {
        var startDate = new DateTime(month.Year, month.Month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);
        
        return await _transactionRepository.GetTotalIncomeByUserIdAsync(userId, startDate, endDate);
    }

    public async Task<decimal> GetMonthlyExpensesAsync(string userId, DateTime month)
    {
        var startDate = new DateTime(month.Year, month.Month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);
        
        return await _transactionRepository.GetTotalExpensesByUserIdAsync(userId, startDate, endDate);
    }

    public async Task<decimal> GetNetWorthAsync(string userId)
    {
        var totalBalance = await GetTotalBalanceAsync(userId);
        return totalBalance; // For now, net worth equals total balance. Can be extended to include assets/liabilities
    }

    public async Task<IEnumerable<Transaction>> GetRecentTransactionsAsync(string userId, int count = 10)
    {
        return await _transactionRepository.GetRecentTransactionsAsync(userId, count);
    }

    public async Task<Dictionary<string, decimal>> GetExpensesByCategoryAsync(string userId, DateTime startDate, DateTime endDate)
    {
        var transactions = await _transactionRepository.GetByUserIdAndDateRangeAsync(userId, startDate, endDate);
        
        return transactions
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => t.Category.Name)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
    }

    public async Task<Dictionary<string, decimal>> GetIncomeByCategoryAsync(string userId, DateTime startDate, DateTime endDate)
    {
        var transactions = await _transactionRepository.GetByUserIdAndDateRangeAsync(userId, startDate, endDate);
        
        return transactions
            .Where(t => t.Type == TransactionType.Income)
            .GroupBy(t => t.Category.Name)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
    }

    public async Task<IEnumerable<Budget>> GetActiveBudgetsAsync(string userId)
    {
        return await _budgetRepository.GetActiveBudgetsByUserIdAsync(userId);
    }

    public async Task<decimal> GetBudgetProgressAsync(int budgetId)
    {
        var budget = await _budgetRepository.GetByIdAsync(budgetId);
        if (budget == null) return 0;
        
        return budget.Amount > 0 ? (budget.SpentAmount / budget.Amount) * 100 : 0;
    }

    public async Task<decimal> GetTotalIncomeByUserIdAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
    {
        return await _transactionRepository.GetTotalIncomeByUserIdAsync(userId, startDate, endDate);
    }

    public async Task<decimal> GetTotalExpensesByUserIdAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
    {
        return await _transactionRepository.GetTotalExpensesByUserIdAsync(userId, startDate, endDate);
    }

    public async Task<IEnumerable<Transaction>> GetTransactionsByDateRangeAsync(string userId, DateTime startDate, DateTime endDate)
    {
        return await _transactionRepository.GetByUserIdAndDateRangeAsync(userId, startDate, endDate);
    }
}
