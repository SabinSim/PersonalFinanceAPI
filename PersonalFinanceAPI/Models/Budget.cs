namespace PersonalFinanceAPI.Models;

public class Budget
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public decimal LimitAmount { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public Category Category { get; set; } = null!;
}