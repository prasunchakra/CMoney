using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CMoney.Models;

public class Transaction
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Description { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string? Notes { get; set; }
    
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    
    [Required]
    public TransactionType Type { get; set; }
    
    [Required]
    public DateTime Date { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign Keys
    [Required]
    public string UserId { get; set; } = string.Empty;
    
    [Required]
    public int AccountId { get; set; }
    
    [Required]
    public int CategoryId { get; set; }
    
    public int? TransferAccountId { get; set; } // For transfer transactions
    
    // Navigation properties
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual Account Account { get; set; } = null!;
    public virtual Category Category { get; set; } = null!;
    public virtual Account? TransferAccount { get; set; }
}

public enum TransactionType
{
    Income,
    Expense,
    Transfer
}
