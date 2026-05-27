using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceAPI.Data;
using PersonalFinanceAPI.DTOs;
using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public TransactionsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/transactions?type=Expense&categoryId=1&year=2026&month=5
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransactionResponseDto>>> GetTransactions(
        [FromQuery] string? type,
        [FromQuery] int? categoryId,
        [FromQuery] int? year,
        [FromQuery] int? month)
    {
        var query = _context.Transactions
            .Include(t => t.Category)
            .AsQueryable();

        if (!string.IsNullOrEmpty(type) && Enum.TryParse<TransactionType>(type, out var parsedType))
            query = query.Where(t => t.Type == parsedType);

        if (categoryId.HasValue)
            query = query.Where(t => t.CategoryId == categoryId);

        if (year.HasValue)
            query = query.Where(t => t.Date.Year == year);

        if (month.HasValue)
            query = query.Where(t => t.Date.Month == month);

        var transactions = await query
            .OrderByDescending(t => t.Date)
            .Select(t => new TransactionResponseDto
            {
                Id = t.Id,
                CategoryId = t.CategoryId,
                CategoryName = t.Category.Name,
                Amount = t.Amount,
                Description = t.Description,
                Date = t.Date,
                Type = t.Type.ToString(),
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            })
            .ToListAsync();

        return Ok(transactions);
    }

    // GET: api/transactions/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TransactionResponseDto>> GetTransaction(int id)
    {
        var t = await _context.Transactions
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (t == null)
            return NotFound();

        return Ok(new TransactionResponseDto
        {
            Id = t.Id,
            CategoryId = t.CategoryId,
            CategoryName = t.Category.Name,
            Amount = t.Amount,
            Description = t.Description,
            Date = t.Date,
            Type = t.Type.ToString(),
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        });
    }

    // POST: api/transactions
    [HttpPost]
    public async Task<ActionResult<TransactionResponseDto>> CreateTransaction(TransactionRequestDto dto)
    {
        if (!Enum.TryParse<TransactionType>(dto.Type, out var type))
            return BadRequest("Type은 'Income' 또는 'Expense' 여야 합니다.");

        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists)
            return BadRequest("존재하지 않는 카테고리입니다.");

        var transaction = new Transaction
        {
            CategoryId = dto.CategoryId,
            Amount = dto.Amount,
            Description = dto.Description,
            Date = dto.Date,
            Type = type
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTransaction), new { id = transaction.Id },
            await GetTransactionResponse(transaction.Id));
    }

    // PUT: api/transactions/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTransaction(int id, TransactionRequestDto dto)
    {
        var transaction = await _context.Transactions.FindAsync(id);

        if (transaction == null)
            return NotFound();

        if (!Enum.TryParse<TransactionType>(dto.Type, out var type))
            return BadRequest("Type은 'Income' 또는 'Expense' 여야 합니다.");

        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists)
            return BadRequest("존재하지 않는 카테고리입니다.");

        transaction.CategoryId = dto.CategoryId;
        transaction.Amount = dto.Amount;
        transaction.Description = dto.Description;
        transaction.Date = dto.Date;
        transaction.Type = type;
        transaction.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/transactions/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransaction(int id)
    {
        var transaction = await _context.Transactions.FindAsync(id);

        if (transaction == null)
            return NotFound();

        _context.Transactions.Remove(transaction);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<TransactionResponseDto> GetTransactionResponse(int id)
    {
        var t = await _context.Transactions
            .Include(t => t.Category)
            .FirstAsync(t => t.Id == id);

        return new TransactionResponseDto
        {
            Id = t.Id,
            CategoryId = t.CategoryId,
            CategoryName = t.Category.Name,
            Amount = t.Amount,
            Description = t.Description,
            Date = t.Date,
            Type = t.Type.ToString(),
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        };
    }
}