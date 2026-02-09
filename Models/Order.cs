namespace OrdersAPI.Models;

public class Order
{
    public int Id { get; set; }
    
    public string CustomerName { get; set; } = string.Empty;
    
    public decimal Amount { get; set; }
    
    public string Status { get; set; } = string.Empty; // e.g., "Pending", "Processing", "Completed", "Cancelled"
    
    public DateTime OrderDate { get; set; }
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime? UpdatedAt { get; set; }
}
