namespace ContactManagement.Api.DTOs;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class ContactQueryParameters
{
    public string? Search { get; set; }
    public string? Tag { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    public string? SortBy { get; set; } = "LastName";
    public bool SortDescending { get; set; } = false;
}