using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Budget> Budgets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Amount 소수점 설정
        modelBuilder.Entity<Transaction>()
            .Property(t => t.Amount)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Budget>()
            .Property(b => b.LimitAmount)
            .HasColumnType("decimal(18,2)");

        // 같은 카테고리·월·년도에 예산 중복 방지
        modelBuilder.Entity<Budget>()
            .HasIndex(b => new { b.CategoryId, b.Month, b.Year })
            .IsUnique();
    }
}