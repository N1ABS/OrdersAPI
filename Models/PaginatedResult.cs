namespace OrdersAPI.Models;

public class PaginatedResult<T>
{
    public List<T> Data { get; set; } = new();
    
    public int Page { get; set; }
    
    public int Limit { get; set; }
    
    public int TotalCount { get; set; }
    
    public int TotalPages { get; set; }
    
    public bool HasNextPage { get; set; }
    
    public bool HasPreviousPage { get; set; }
}
