namespace PersonalFinanceAPI.DTOs;

// 카테고리 생성/수정 시 받는 데이터
public class CategoryRequestDto
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // "Income" or "Expense"
    public string? Icon { get; set; }
}

// 카테고리 응답 시 보내는 데이터
public class CategoryResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? Icon { get; set; }
    public DateTime CreatedAt { get; set; }
}