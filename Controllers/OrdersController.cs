using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrdersAPI.Data;
using OrdersAPI.Models;

namespace OrdersAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(ApplicationDbContext context, ILogger<OrdersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Creates a new order
    /// </summary>
    /// <param name="createOrderDto">Order details</param>
    /// <returns>The created order</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Order>> CreateOrder([FromBody] CreateOrderDto createOrderDto)
    {
        // Validate input
        if (string.IsNullOrWhiteSpace(createOrderDto.CustomerName))
        {
            return BadRequest("Customer name is required");
        }

        if (createOrderDto.Amount <= 0)
        {
            return BadRequest("Amount must be greater than zero");
        }

        // Create new order
        var order = new Order
        {
            CustomerName = createOrderDto.CustomerName,
            Amount = createOrderDto.Amount,
            Status = createOrderDto.Status,
            OrderDate = createOrderDto.OrderDate != default ? createOrderDto.OrderDate : DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Order {OrderId} created successfully", order.Id);

        return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
    }

    /// <summary>
    /// Gets a single order by ID
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <returns>The order with the specified ID</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Order>> GetOrderById(int id)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order == null)
        {
            return NotFound($"Order with ID {id} not found");
        }

        return Ok(order);
    }

    /// <summary>
    /// Gets orders with pagination and filtering support
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="limit">Number of items per page (default: 10, max: 100)</param>
    /// <param name="status">Filter by order status (e.g., "Pending", "Processing", "Completed", "Cancelled")</param>
    /// <param name="minAmount">Filter by minimum order amount</param>
    /// <param name="maxAmount">Filter by maximum order amount</param>
    /// <param name="startDate">Filter by start date (inclusive)</param>
    /// <param name="endDate">Filter by end date (inclusive)</param>
    /// <returns>Paginated list of orders</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PaginatedResult<Order>>> GetOrders(
        [FromQuery] int page = 1,
        [FromQuery] int limit = 10,
        [FromQuery] string? status = null,
        [FromQuery] decimal? minAmount = null,
        [FromQuery] decimal? maxAmount = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        // PAGINATION IMPLEMENTATION
        // --------------------------------------------------
        // Pagination helps to manage large datasets by breaking them into smaller chunks (pages)
        // This improves performance and user experience
        
        // Step 1: Validate pagination parameters
        // Ensure page number is at least 1
        if (page < 1)
        {
            return BadRequest("Page number must be greater than or equal to 1");
        }

        // Cap the limit to prevent excessive data retrieval
        // Minimum 1, maximum 100 items per page
        if (limit < 1)
        {
            limit = 1;
        }
        if (limit > 100)
        {
            limit = 100;
        }

        // Step 2: Start with the base query
        // This is the starting point before applying any filters or pagination
        IQueryable<Order> query = _context.Orders;

        // Step 3: Apply filters (if provided)
        // Filters narrow down the dataset based on specific criteria
        // Each filter is applied conditionally only if a value is provided
        
        // Filter by status (exact match, case-insensitive)
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(o => o.Status.ToLower() == status.ToLower());
        }

        // Filter by minimum amount (greater than or equal to)
        if (minAmount.HasValue)
        {
            query = query.Where(o => o.Amount >= minAmount.Value);
        }

        // Filter by maximum amount (less than or equal to)
        if (maxAmount.HasValue)
        {
            query = query.Where(o => o.Amount <= maxAmount.Value);
        }

        // Filter by date range
        // startDate: Orders on or after this date
        if (startDate.HasValue)
        {
            query = query.Where(o => o.OrderDate >= startDate.Value);
        }

        // endDate: Orders on or before this date
        if (endDate.HasValue)
        {
            query = query.Where(o => o.OrderDate <= endDate.Value);
        }

        // Step 4: Get the total count of filtered results
        // This is done BEFORE pagination to know how many total items match the filters
        // Important: This count reflects filtered data, not the entire dataset
        var totalCount = await query.CountAsync();

        // Step 5: Calculate pagination metadata
        // totalPages: How many pages are needed to display all results
        // Formula: Ceiling division of totalCount by limit
        // Example: 25 items with limit 10 = 3 pages (10 + 10 + 5)
        var totalPages = (int)Math.Ceiling(totalCount / (double)limit);

        // Step 6: Apply sorting
        // Sort by OrderDate in descending order (newest first)
        // This ensures consistent ordering across page requests
        query = query.OrderByDescending(o => o.OrderDate);

        // Step 7: Apply pagination using Skip and Take
        // Skip: Calculates how many items to skip based on the current page
        // Formula: (page - 1) * limit
        // Example: Page 3 with limit 10 = Skip 20 items (pages 1 and 2)
        // Take: Limits the number of items returned to the specified limit
        var orders = await query
            .Skip((page - 1) * limit)  // Skip items from previous pages
            .Take(limit)                // Take only 'limit' number of items
            .ToListAsync();             // Execute the query and get results

        // Step 8: Create and return paginated response
        // This response object contains both the data and metadata about pagination
        var result = new PaginatedResult<Order>
        {
            Data = orders,                          // The actual order data for this page
            Page = page,                            // Current page number
            Limit = limit,                          // Items per page
            TotalCount = totalCount,                // Total number of items (after filtering)
            TotalPages = totalPages,                // Total number of pages
            HasNextPage = page < totalPages,        // Can user navigate to next page?
            HasPreviousPage = page > 1              // Can user navigate to previous page?
        };

        // Log the pagination details for monitoring and debugging
        _logger.LogInformation(
            "Retrieved page {Page} of {TotalPages} with {Count} orders (Total: {TotalCount})",
            page, totalPages, orders.Count, totalCount);

        return Ok(result);
    }

    /// <summary>
    /// Updates an existing order
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <param name="updateOrderDto">Updated order details</param>
    /// <returns>The updated order</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Order>> UpdateOrder(int id, [FromBody] CreateOrderDto updateOrderDto)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order == null)
        {
            return NotFound($"Order with ID {id} not found");
        }

        // Update order properties
        order.CustomerName = updateOrderDto.CustomerName;
        order.Amount = updateOrderDto.Amount;
        order.Status = updateOrderDto.Status;
        order.OrderDate = updateOrderDto.OrderDate;
        order.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Order {OrderId} updated successfully", order.Id);

        return Ok(order);
    }

    /// <summary>
    /// Deletes an order
    /// </summary>
    /// <param name="id">Order ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order == null)
        {
            return NotFound($"Order with ID {id} not found");
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Order {OrderId} deleted successfully", order.Id);

        return NoContent();
    }
}
