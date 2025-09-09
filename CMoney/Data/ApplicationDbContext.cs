using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CMoney.Models;

namespace CMoney.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Account> Accounts { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Budget> Budgets { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure ApplicationUser
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
        });

        // Configure Account
        builder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Currency).IsRequired().HasMaxLength(3);
            
            entity.HasOne(e => e.User)
                .WithMany(u => u.Accounts)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Category
        builder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Color).HasMaxLength(7);
            entity.Property(e => e.Icon).HasMaxLength(50);
            
            entity.HasOne(e => e.User)
                .WithMany(u => u.Categories)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(e => e.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Transaction
        builder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
            
            entity.HasOne(e => e.User)
                .WithMany(u => u.Transactions)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(e => e.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(e => e.Category)
                .WithMany(c => c.Transactions)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(e => e.TransferAccount)
                .WithMany()
                .HasForeignKey(e => e.TransferAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Budget
        builder.Entity<Budget>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.SpentAmount).HasColumnType("decimal(18,2)");
            
            entity.HasOne(e => e.User)
                .WithMany(u => u.Budgets)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.Category)
                .WithMany(c => c.Budgets)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Seed default data
        SeedDefaultData(builder);
    }

    private void SeedDefaultData(ModelBuilder builder)
    {
        // Create a system user for default categories
        var systemUser = new ApplicationUser
        {
            Id = "system",
            UserName = "system",
            NormalizedUserName = "SYSTEM",
            Email = "system@cmoney.local",
            NormalizedEmail = "SYSTEM@CMONEY.LOCAL",
            EmailConfirmed = true,
            FirstName = "System",
            LastName = "User",
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            SecurityStamp = Guid.NewGuid().ToString(),
            ConcurrencyStamp = Guid.NewGuid().ToString()
        };

        builder.Entity<ApplicationUser>().HasData(systemUser);

        // Seed default categories
        var defaultCategories = new List<Category>
        {
            // Income Categories
            new Category { Id = 1, Name = "Salary", Type = CategoryType.Income, Color = "#28a745", Icon = "fas fa-money-bill-wave", UserId = "system", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true },
            new Category { Id = 2, Name = "Freelance", Type = CategoryType.Income, Color = "#17a2b8", Icon = "fas fa-laptop", UserId = "system", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true },
            new Category { Id = 3, Name = "Investment", Type = CategoryType.Income, Color = "#6f42c1", Icon = "fas fa-chart-line", UserId = "system", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true },
            new Category { Id = 4, Name = "Other Income", Type = CategoryType.Income, Color = "#20c997", Icon = "fas fa-gift", UserId = "system", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true },
            
            // Expense Categories
            new Category { Id = 5, Name = "Food & Dining", Type = CategoryType.Expense, Color = "#fd7e14", Icon = "fas fa-utensils", UserId = "system", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true },
            new Category { Id = 6, Name = "Transportation", Type = CategoryType.Expense, Color = "#6c757d", Icon = "fas fa-car", UserId = "system", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true },
            new Category { Id = 7, Name = "Shopping", Type = CategoryType.Expense, Color = "#e83e8c", Icon = "fas fa-shopping-bag", UserId = "system", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true },
            new Category { Id = 8, Name = "Entertainment", Type = CategoryType.Expense, Color = "#ffc107", Icon = "fas fa-film", UserId = "system", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true },
            new Category { Id = 9, Name = "Bills & Utilities", Type = CategoryType.Expense, Color = "#dc3545", Icon = "fas fa-file-invoice", UserId = "system", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true },
            new Category { Id = 10, Name = "Healthcare", Type = CategoryType.Expense, Color = "#6f42c1", Icon = "fas fa-heartbeat", UserId = "system", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true },
            new Category { Id = 11, Name = "Education", Type = CategoryType.Expense, Color = "#20c997", Icon = "fas fa-graduation-cap", UserId = "system", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true },
            new Category { Id = 12, Name = "Other Expenses", Type = CategoryType.Expense, Color = "#6c757d", Icon = "fas fa-ellipsis-h", UserId = "system", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true }
        };

        builder.Entity<Category>().HasData(defaultCategories);
    }
}
