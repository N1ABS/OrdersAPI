namespace OrdersAPI.Models;

public class CreateOrderDto
{
    public string CustomerName { get; set; } = string.Empty;
    
    public decimal Amount { get; set; }
    
    public string Status { get; set; } = "Pending";
    
    public DateTime OrderDate { get; set; }
}
