using Microsoft.EntityFrameworkCore;
using CMoney.Data;
using CMoney.Interfaces;
using CMoney.Models;

namespace CMoney.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Category>> GetByUserIdAsync(string userId)
    {
        return await _dbSet
            .Where(c => c.UserId == userId || c.UserId == "system")
            .Include(c => c.SubCategories)
            .OrderBy(c => c.Type)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetByTypeAsync(CategoryType type)
    {
        return await _dbSet
            .Where(c => c.Type == type && c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetByUserIdAndTypeAsync(string userId, CategoryType type)
    {
        return await _dbSet
            .Where(c => (c.UserId == userId || c.UserId == "system") && c.Type == type && c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetParentCategoriesAsync(string userId)
    {
        return await _dbSet
            .Where(c => (c.UserId == userId || c.UserId == "system") && c.ParentCategoryId == null && c.IsActive)
            .Include(c => c.SubCategories)
            .OrderBy(c => c.Type)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentCategoryId)
    {
        return await _dbSet
            .Where(c => c.ParentCategoryId == parentCategoryId && c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}
