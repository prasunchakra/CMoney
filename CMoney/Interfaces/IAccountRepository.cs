using CMoney.Models;

namespace CMoney.Interfaces;

public interface IAccountRepository : IRepository<Account>
{
    Task<IEnumerable<Account>> GetByUserIdAsync(string userId);
    Task<Account?> GetByIdAndUserIdAsync(int id, string userId);
    Task<decimal> GetTotalBalanceByUserIdAsync(string userId);
    Task<IEnumerable<Account>> GetActiveAccountsByUserIdAsync(string userId);
}
