using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController : ControllerBase
{
    private readonly AppDbContext _context;

    public StatisticsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/statistics/summary?year=2026&month=5
    [HttpGet("summary")]
    public async Task<ActionResult<MonthlySummaryDto>> GetMonthlySummary(
        [FromQuery] int year,
        [FromQuery] int month)
    {
        var transactions = await _context.Transactions
            .Where(t => t.Date.Year == year && t.Date.Month == month)
            .ToListAsync();

        var totalIncome = transactions
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => t.Amount);

        var totalExpense = transactions
            .Where(t => t.Type == TransactionType.Expense)
            .Sum(t => t.Amount);

        return Ok(new MonthlySummaryDto
        {
            Year = year,
            Month = month,
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            NetAmount = totalIncome - totalExpense
        });
    }

    // GET: api/statistics/by-category?year=2026&month=5
    [HttpGet("by-category")]
    public async Task<ActionResult<IEnumerable<CategoryStatDto>>> GetByCategory(
        [FromQuery] int year,
        [FromQuery] int month)
    {
        var grouped = await _context.Transactions
            .Include(t => t.Category)
            .Where(t => t.Date.Year == year &&
                        t.Date.Month == month &&
                        t.Type == TransactionType.Expense)
            .GroupBy(t => new { t.CategoryId, t.Category.Name, t.Category.Icon })
            .Select(g => new
            {
                g.Key.CategoryId,
                g.Key.Name,
                g.Key.Icon,
                Total = (decimal)g.Sum(t => (double)t.Amount)
            })
            .ToListAsync();

        var grandTotal = grouped.Sum(g => g.Total);

        var result = grouped.Select(g => new CategoryStatDto
        {
            CategoryId = g.CategoryId,
            CategoryName = g.Name,
            Icon = g.Icon,
            TotalAmount = g.Total,
            Percentage = grandTotal == 0 ? 0 : Math.Round(g.Total / grandTotal * 100, 1)
        })
        .OrderByDescending(g => g.TotalAmount)
        .ToList();

        return Ok(result);
    }

    // GET: api/statistics/budget-vs-actual?year=2026&month=5
    [HttpGet("budget-vs-actual")]
    public async Task<ActionResult<IEnumerable<BudgetVsActualDto>>> GetBudgetVsActual(
        [FromQuery] int year,
        [FromQuery] int month)
    {
        var budgets = await _context.Budgets
            .Include(b => b.Category)
            .Where(b => b.Year == year && b.Month == month)
            .ToListAsync();

        var result = new List<BudgetVsActualDto>();

        foreach (var budget in budgets)
        {
            var actual = (decimal)await _context.Transactions
                .Where(t => t.CategoryId == budget.CategoryId &&
                            t.Date.Year == year &&
                            t.Date.Month == month &&
                            t.Type == TransactionType.Expense)
                .SumAsync(t => (double)t.Amount);

            result.Add(new BudgetVsActualDto
            {
                CategoryId = budget.CategoryId,
                CategoryName = budget.Category.Name,
                Icon = budget.Category.Icon,
                LimitAmount = budget.LimitAmount,
                ActualAmount = actual,
                Remaining = budget.LimitAmount - actual,
                IsOver = actual > budget.LimitAmount
            });
        }

        return Ok(result);
    }

    // GET: api/statistics/trend?year=2026
    [HttpGet("trend")]
    public async Task<ActionResult<IEnumerable<MonthlyTrendDto>>> GetYearlyTrend(
        [FromQuery] int year)
    {
        var transactions = await _context.Transactions
            .Where(t => t.Date.Year == year)
            .ToListAsync();

        var result = Enumerable.Range(1, 12).Select(m => new MonthlyTrendDto
        {
            Month = m,
            TotalIncome = transactions
                .Where(t => t.Date.Month == m && t.Type == TransactionType.Income)
                .Sum(t => t.Amount),
            TotalExpense = transactions
                .Where(t => t.Date.Month == m && t.Type == TransactionType.Expense)
                .Sum(t => t.Amount)
        }).ToList();

        return Ok(result);
    }

    // GET: api/statistics/top-expenses?year=2026&month=5&count=5
    [HttpGet("top-expenses")]
    public async Task<ActionResult<IEnumerable<TopExpenseDto>>> GetTopExpenses(
        [FromQuery] int year,
        [FromQuery] int month,
        [FromQuery] int count = 5)
    {
        var result = await _context.Transactions
            .Include(t => t.Category)
            .Where(t => t.Date.Year == year &&
                        t.Date.Month == month &&
                        t.Type == TransactionType.Expense)
            .OrderByDescending(t => (double)t.Amount)
            .Take(count)
            .Select(t => new TopExpenseDto
            {
                Id = t.Id,
                CategoryName = t.Category.Name,
                Amount = t.Amount,
                Description = t.Description,
                Date = t.Date
            })
            .ToListAsync();

        return Ok(result);
    }
}