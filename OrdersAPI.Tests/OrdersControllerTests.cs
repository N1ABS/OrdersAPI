using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using OrdersAPI.Controllers;
using OrdersAPI.Data;
using OrdersAPI.Models;
using Xunit;

namespace OrdersAPI.Tests;

public class OrdersControllerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly OrdersController _controller;
    private readonly Mock<ILogger<OrdersController>> _loggerMock;

    public OrdersControllerTests()
    {
        var connection = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
        connection.Open();
        
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        _context = new ApplicationDbContext(options);
        _context.Database.EnsureCreated();
        _loggerMock = new Mock<ILogger<OrdersController>>();
        _controller = new OrdersController(_context, _loggerMock.Object);

        // Seed test data
        SeedTestData();
    }

    private void SeedTestData()
    {
        // Clear any existing seed data
        _context.Orders.RemoveRange(_context.Orders);
        _context.SaveChanges();
        
        var orders = new List<Order>
        {
            new Order { Id = 1, CustomerName = "John Doe", Amount = 150.50m, Status = "Completed", OrderDate = new DateTime(2026, 1, 15), CreatedAt = DateTime.UtcNow },
            new Order { Id = 2, CustomerName = "Jane Smith", Amount = 299.99m, Status = "Processing", OrderDate = new DateTime(2026, 1, 20), CreatedAt = DateTime.UtcNow },
            new Order { Id = 3, CustomerName = "Bob Johnson", Amount = 75.25m, Status = "Pending", OrderDate = new DateTime(2026, 2, 1), CreatedAt = DateTime.UtcNow },
            new Order { Id = 4, CustomerName = "Alice Brown", Amount = 450.00m, Status = "Completed", OrderDate = new DateTime(2026, 2, 5), CreatedAt = DateTime.UtcNow },
            new Order { Id = 5, CustomerName = "Charlie Wilson", Amount = 125.75m, Status = "Cancelled", OrderDate = new DateTime(2026, 2, 8), CreatedAt = DateTime.UtcNow }
        };

        _context.Orders.AddRange(orders);
        _context.SaveChanges();
    }

    // TEST 1: Create Order - Success
    [Fact]
    public async Task CreateOrder_WithValidData_ReturnsCreatedResult()
    {
        // Arrange
        var createDto = new CreateOrderDto
        {
            CustomerName = "New Customer",
            Amount = 99.99m,
            Status = "Pending",
            OrderDate = DateTime.UtcNow
        };

        // Act
        var result = await _controller.CreateOrder(createDto);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var order = createdResult.Value.Should().BeOfType<Order>().Subject;
        order.CustomerName.Should().Be("New Customer");
        order.Amount.Should().Be(99.99m);
        order.Status.Should().Be("Pending");
    }

    // TEST 2: Create Order - Invalid Customer Name
    [Fact]
    public async Task CreateOrder_WithEmptyCustomerName_ReturnsBadRequest()
    {
        // Arrange
        var createDto = new CreateOrderDto
        {
            CustomerName = "",
            Amount = 99.99m,
            Status = "Pending",
            OrderDate = DateTime.UtcNow
        };

        // Act
        var result = await _controller.CreateOrder(createDto);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    // TEST 3: Create Order - Invalid Amount
    [Fact]
    public async Task CreateOrder_WithZeroAmount_ReturnsBadRequest()
    {
        // Arrange
        var createDto = new CreateOrderDto
        {
            CustomerName = "Test Customer",
            Amount = 0,
            Status = "Pending",
            OrderDate = DateTime.UtcNow
        };

        // Act
        var result = await _controller.CreateOrder(createDto);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    // TEST 4: Get Order By ID - Success
    [Fact]
    public async Task GetOrderById_WithValidId_ReturnsOrder()
    {
        // Act
        var result = await _controller.GetOrderById(1);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var order = okResult.Value.Should().BeOfType<Order>().Subject;
        order.Id.Should().Be(1);
        order.CustomerName.Should().Be("John Doe");
    }

    // TEST 5: Get Order By ID - Not Found
    [Fact]
    public async Task GetOrderById_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetOrderById(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    // TEST 6: Get Orders - Basic Pagination
    [Fact]
    public async Task GetOrders_WithDefaultPagination_ReturnsFirstPage()
    {
        // Act
        var result = await _controller.GetOrders(page: 1, limit: 3);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var paginatedResult = okResult.Value.Should().BeOfType<PaginatedResult<Order>>().Subject;
        paginatedResult.Data.Count.Should().Be(3);
        paginatedResult.Page.Should().Be(1);
        paginatedResult.Limit.Should().Be(3);
        paginatedResult.TotalCount.Should().Be(5);
        paginatedResult.TotalPages.Should().Be(2);
        paginatedResult.HasNextPage.Should().BeTrue();
        paginatedResult.HasPreviousPage.Should().BeFalse();
    }

    // TEST 7: Get Orders - Second Page
    [Fact]
    public async Task GetOrders_WithSecondPage_ReturnsCorrectPage()
    {
        // Act
        var result = await _controller.GetOrders(page: 2, limit: 3);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var paginatedResult = okResult.Value.Should().BeOfType<PaginatedResult<Order>>().Subject;
        paginatedResult.Data.Count.Should().Be(2);
        paginatedResult.Page.Should().Be(2);
        paginatedResult.HasNextPage.Should().BeFalse();
        paginatedResult.HasPreviousPage.Should().BeTrue();
    }

    // TEST 8: Get Orders - Invalid Page Number
    [Fact]
    public async Task GetOrders_WithInvalidPageNumber_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.GetOrders(page: 0, limit: 10);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    // TEST 9: Get Orders - Filter By Status
    [Fact]
    public async Task GetOrders_FilterByStatus_ReturnsFilteredResults()
    {
        // Act
        var result = await _controller.GetOrders(status: "Completed");

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var paginatedResult = okResult.Value.Should().BeOfType<PaginatedResult<Order>>().Subject;
        paginatedResult.Data.Count.Should().Be(2);
        paginatedResult.TotalCount.Should().Be(2);
        paginatedResult.Data.Should().AllSatisfy(o => o.Status.Should().Be("Completed"));
    }

    // TEST 10: Get Orders - Filter By Amount Range
    [Fact]
    public async Task GetOrders_FilterByAmountRange_ReturnsFilteredResults()
    {
        // Act
        var result = await _controller.GetOrders(minAmount: 100, maxAmount: 300);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var paginatedResult = okResult.Value.Should().BeOfType<PaginatedResult<Order>>().Subject;
        paginatedResult.Data.Should().AllSatisfy(o =>
        {
            o.Amount.Should().BeGreaterThanOrEqualTo(100);
            o.Amount.Should().BeLessThanOrEqualTo(300);
        });
        paginatedResult.TotalCount.Should().Be(3); // Orders with amounts: 150.50, 299.99, 125.75
    }

    // TEST 11: Get Orders - Filter By Date Range
    [Fact]
    public async Task GetOrders_FilterByDateRange_ReturnsFilteredResults()
    {
        // Act
        var result = await _controller.GetOrders(
            startDate: new DateTime(2026, 2, 1),
            endDate: new DateTime(2026, 2, 28));

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var paginatedResult = okResult.Value.Should().BeOfType<PaginatedResult<Order>>().Subject;
        paginatedResult.TotalCount.Should().Be(3); // Orders in February
        paginatedResult.Data.Should().AllSatisfy(o =>
        {
            o.OrderDate.Should().BeOnOrAfter(new DateTime(2026, 2, 1));
            o.OrderDate.Should().BeOnOrBefore(new DateTime(2026, 2, 28));
        });
    }

    // TEST 12: Get Orders - Combined Filters with Pagination
    [Fact]
    public async Task GetOrders_WithCombinedFilters_ReturnsFilteredAndPaginatedResults()
    {
        // Act
        var result = await _controller.GetOrders(
            page: 1,
            limit: 10,
            status: "Completed",
            minAmount: 100);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var paginatedResult = okResult.Value.Should().BeOfType<PaginatedResult<Order>>().Subject;
        paginatedResult.Data.Should().AllSatisfy(o =>
        {
            o.Status.Should().Be("Completed");
            o.Amount.Should().BeGreaterThanOrEqualTo(100);
        });
        paginatedResult.TotalCount.Should().Be(2);
    }

    // TEST 13: Update Order - Success
    [Fact]
    public async Task UpdateOrder_WithValidData_ReturnsUpdatedOrder()
    {
        // Arrange
        var updateDto = new CreateOrderDto
        {
            CustomerName = "Updated Name",
            Amount = 199.99m,
            Status = "Processing",
            OrderDate = DateTime.UtcNow
        };

        // Act
        var result = await _controller.UpdateOrder(1, updateDto);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var order = okResult.Value.Should().BeOfType<Order>().Subject;
        order.CustomerName.Should().Be("Updated Name");
        order.Amount.Should().Be(199.99m);
        order.Status.Should().Be("Processing");
        order.UpdatedAt.Should().NotBeNull();
    }

    // TEST 14: Update Order - Not Found
    [Fact]
    public async Task UpdateOrder_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var updateDto = new CreateOrderDto
        {
            CustomerName = "Updated Name",
            Amount = 199.99m,
            Status = "Processing",
            OrderDate = DateTime.UtcNow
        };

        // Act
        var result = await _controller.UpdateOrder(999, updateDto);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    // TEST 15: Delete Order - Success
    [Fact]
    public async Task DeleteOrder_WithValidId_ReturnsNoContent()
    {
        // Act
        var result = await _controller.DeleteOrder(1);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        
        // Verify order was deleted
        var deletedOrder = await _context.Orders.FindAsync(1);
        deletedOrder.Should().BeNull();
    }

    // TEST 16: Delete Order - Not Found
    [Fact]
    public async Task DeleteOrder_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.DeleteOrder(999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
