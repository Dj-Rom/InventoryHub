namespace InventoryHub.Shared;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Error { get; set; }
    public string? Message { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public PaginationMeta? Pagination { get; set; }
}

public class PaginationMeta
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
    public int ItemsPerPage { get; set; }
}

public class StatsResponse
{
    public int TotalProducts { get; set; }
    public decimal TotalValue { get; set; }
    public int LowStock { get; set; }
    public Dictionary<string, CategoryStats> CategoryStats { get; set; } = new();
}

public class CategoryStats
{
    public int Count { get; set; }
    public decimal Value { get; set; }
}