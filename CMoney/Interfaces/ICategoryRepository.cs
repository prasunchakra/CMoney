using CMoney.Models;

namespace CMoney.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<IEnumerable<Category>> GetByUserIdAsync(string userId);
    Task<IEnumerable<Category>> GetByTypeAsync(CategoryType type);
    Task<IEnumerable<Category>> GetByUserIdAndTypeAsync(string userId, CategoryType type);
    Task<IEnumerable<Category>> GetParentCategoriesAsync(string userId);
    Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentCategoryId);
}
