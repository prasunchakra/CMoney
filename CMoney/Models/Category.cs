using System.ComponentModel.DataAnnotations;

namespace CMoney.Models;

public class Category
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [Required]
    public CategoryType Type { get; set; }
    
    [StringLength(7)]
    public string? Color { get; set; } // Hex color code
    
    [StringLength(50)]
    public string? Icon { get; set; } // Icon name or class
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Keys
    [Required]
    public string UserId { get; set; } = string.Empty;
    
    public int? ParentCategoryId { get; set; }
    
    // Navigation properties
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual Category? ParentCategory { get; set; }
    public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>();
    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public virtual ICollection<Budget> Budgets { get; set; } = new List<Budget>();
}

public enum CategoryType
{
    Income,
    Expense,
    Transfer
}
