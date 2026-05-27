using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BudgetsController : ControllerBase
{
    private readonly AppDbContext _context;

    public BudgetsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/budgets?year=2026&month=5
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BudgetResponseDto>>> GetBudgets(
        [FromQuery] int? year,
        [FromQuery] int? month)
    {
        var query = _context.Budgets
            .Include(b => b.Category)
            .AsQueryable();

        if (year.HasValue)
            query = query.Where(b => b.Year == year);

        if (month.HasValue)
            query = query.Where(b => b.Month == month);

        var budgets = await query
            .Select(b => new BudgetResponseDto
            {
                Id = b.Id,
                CategoryId = b.CategoryId,
                CategoryName = b.Category.Name,
                LimitAmount = b.LimitAmount,
                Month = b.Month,
                Year = b.Year,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync();

        return Ok(budgets);
    }

    // POST: api/budgets
    [HttpPost]
    public async Task<ActionResult<BudgetResponseDto>> CreateBudget(BudgetRequestDto dto)
    {
        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists)
            return BadRequest("존재하지 않는 카테고리입니다.");

        var duplicate = await _context.Budgets.AnyAsync(b =>
            b.CategoryId == dto.CategoryId &&
            b.Month == dto.Month &&
            b.Year == dto.Year);

        if (duplicate)
            return BadRequest("해당 카테고리의 예산이 이미 존재합니다.");

        var budget = new Budget
        {
            CategoryId = dto.CategoryId,
            LimitAmount = dto.LimitAmount,
            Month = dto.Month,
            Year = dto.Year
        };

        _context.Budgets.Add(budget);
        await _context.SaveChangesAsync();

        var response = await _context.Budgets
            .Include(b => b.Category)
            .Where(b => b.Id == budget.Id)
            .Select(b => new BudgetResponseDto
            {
                Id = b.Id,
                CategoryId = b.CategoryId,
                CategoryName = b.Category.Name,
                LimitAmount = b.LimitAmount,
                Month = b.Month,
                Year = b.Year,
                CreatedAt = b.CreatedAt
            })
            .FirstAsync();

        return CreatedAtAction(nameof(GetBudgets), response);
    }

    // PUT: api/budgets/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBudget(int id, BudgetRequestDto dto)
    {
        var budget = await _context.Budgets.FindAsync(id);

        if (budget == null)
            return NotFound();

        var duplicate = await _context.Budgets.AnyAsync(b =>
            b.CategoryId == dto.CategoryId &&
            b.Month == dto.Month &&
            b.Year == dto.Year &&
            b.Id != id);

        if (duplicate)
            return BadRequest("해당 카테고리의 예산이 이미 존재합니다.");

        budget.CategoryId = dto.CategoryId;
        budget.LimitAmount = dto.LimitAmount;
        budget.Month = dto.Month;
        budget.Year = dto.Year;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/budgets/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBudget(int id)
    {
        var budget = await _context.Budgets.FindAsync(id);

        if (budget == null)
            return NotFound();

        _context.Budgets.Remove(budget);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}