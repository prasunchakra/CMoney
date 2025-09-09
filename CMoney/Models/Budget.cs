using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMoney.Models;

public class Budget
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal SpentAmount { get; set; } = 0;
    
    [Required]
    public BudgetPeriod Period { get; set; }
    
    [Required]
    public DateTime StartDate { get; set; }
    
    [Required]
    public DateTime EndDate { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Keys
    [Required]
    public string UserId { get; set; } = string.Empty;
    
    public int? CategoryId { get; set; } // Null for overall budget
    
    // Navigation properties
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual Category? Category { get; set; }
}

public enum BudgetPeriod
{
    Weekly,
    Monthly,
    Quarterly,
    Yearly,
    Custom
}
