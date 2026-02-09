# Orders Management API

A production-ready REST API for managing orders with advanced pagination, filtering, and comprehensive testing built with ASP.NET Core 8.0 and Entity Framework Core.

## 📋 Table of Contents

- [Features](#features)
- [Technology Stack](#technology-stack)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Setup & Running](#setup--running)
- [API Endpoints](#api-endpoints)
- [Usage Examples](#usage-examples)
- [Testing](#testing)
- [Project Structure](#project-structure)
- [Configuration](#configuration)

## ✨ Features

- **Full CRUD Operations** - Create, Read, Update, and Delete orders
- **Advanced Pagination** - Efficient page-based pagination with metadata
- **Powerful Filtering** - Filter by status, amount range, and date range
- **SQLite Database** - Persistent storage pre-seeded with 50 sample orders
- **Swagger/OpenAPI** - Interactive API documentation
- **Comprehensive Logging** - Request/response logging for monitoring
- **Input Validation** - Robust validation for all inputs
- **Unit Testing** - 16 comprehensive test cases with XUnit, Moq, and FluentAssertions
- **Production Ready** - Follows REST best practices and conventions

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Database**: Entity Framework Core with SQLite
- **API Documentation**: Swagger/Swashbuckle
- **Testing**: XUnit, Moq, FluentAssertions
- **Language**: C# 12

## 📦 Prerequisites

Before you begin, ensure you have the following installed:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- A code editor:
  - [Visual Studio 2022](https://visualstudio.microsoft.com/) (recommended), or
  - [Visual Studio Code](https://code.visualstudio.com/) with C# extension, or
  - [JetBrains Rider](https://www.jetbrains.com/rider/)
- **Optional**: [Postman](https://www.postman.com/) or [curl](https://curl.se/) for API testing

### Verify Prerequisites

Check your .NET version:
```bash
dotnet --version
```
Should output `8.0.x` or higher.

## 🚀 Installation

### 1. Clone or Download the Repository

If you have the project as a zip file, extract it. Otherwise, if using Git:
```bash
git clone <repository-url>
cd OrdersAPI
```

### 2. Restore NuGet Packages

Restore all required dependencies:
```bash
dotnet restore
```

This will download:
- Microsoft.EntityFrameworkCore (8.0.0)
- Microsoft.EntityFrameworkCore.Sqlite (8.0.0)
- Swashbuckle.AspNetCore (6.5.0)
- And other required packages

### 3. Build the Project

Compile the application:
```bash
dotnet build
```

Expected output:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

## ▶️ Setup & Running

### Running the API

Start the development server:

```bash
dotnet run
```

Or for automatic reload on file changes:
```bash
dotnet watch run
```

The API will start and display:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### Access Points

Once running, you can access:

| Service | URL | Description |
|---------|-----|-------------|
| **Swagger UI** | https://localhost:5001/swagger | Interactive API documentation |
| **API Base** | https://localhost:5001/api/orders | REST API endpoints |
| **HTTP (Alt)** | http://localhost:5000/api/orders | Non-HTTPS endpoint |

### Initial Database

The API automatically seeds **50 sample orders** on startup with:
- Various customer names
- Random amounts between $50 and $1000
- Different statuses (Pending, Processing, Completed, Cancelled)
- Dates from January to February 2026

## 📚 API Endpoints

### Base URL
```
https://localhost:5001/api/orders
```

### Endpoint Overview

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/orders` | Get all orders with pagination and filtering |
| GET | `/api/orders/{id}` | Get a specific order by ID |
| POST | `/api/orders` | Create a new order |
| PUT | `/api/orders/{id}` | Update an existing order |
| DELETE | `/api/orders/{id}` | Delete an order |

---

### 1. Create Order

**`POST /api/orders`**

Creates a new order in the system.

#### Request Headers
```
Content-Type: application/json
```

#### Request Body
```json
{
  "customerName": "John Doe",
  "amount": 150.50,
  "status": "Pending",
  "orderDate": "2026-02-09T10:30:00Z"
}
```

#### Request Body Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| customerName | string | ✅ Yes | Customer's full name (cannot be empty) |
| amount | decimal | ✅ Yes | Order amount (must be > 0) |
| status | string | ✅ Yes | Order status (Pending, Processing, Completed, Cancelled) |
| orderDate | datetime | ✅ Yes | Date and time of the order (ISO 8601 format) |

#### Response: `201 Created`
```json
{
  "id": 51,
  "customerName": "John Doe",
  "amount": 150.50,
  "status": "Pending",
  "orderDate": "2026-02-09T10:30:00Z",
  "createdAt": "2026-02-09T14:23:45Z",
  "updatedAt": null
}
```

#### Response Headers
```
Location: /api/orders/51
```

#### Error Responses

**`400 Bad Request`** - Invalid input
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Customer name is required"
}
```

---

### 2. Get Order by ID

**`GET /api/orders/{id}`**

Retrieves a single order by its unique identifier.

#### Path Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| id | integer | ✅ Yes | Order ID |

#### Response: `200 OK`
```json
{
  "id": 1,
  "customerName": "Alice Johnson",
  "amount": 245.75,
  "status": "Completed",
  "orderDate": "2026-01-15T08:30:00Z",
  "createdAt": "2026-01-15T08:30:00Z",
  "updatedAt": null
}
```

#### Error Responses

**`404 Not Found`** - Order doesn't exist
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404,
  "detail": "Order with ID 999 not found"
}
```

---

### 3. Get Orders (Paginated & Filtered)

**`GET /api/orders`**

Retrieves a paginated list of orders with optional filtering.

#### Query Parameters

| Parameter | Type | Required | Default | Description |
|-----------|------|----------|---------|-------------|
| page | integer | ❌ No | 1 | Page number (min: 1) |
| limit | integer | ❌ No | 10 | Items per page (min: 1, max: 100) |
| status | string | ❌ No | - | Filter by order status (case-insensitive) |
| minAmount | decimal | ❌ No | - | Minimum order amount (inclusive) |
| maxAmount | decimal | ❌ No | - | Maximum order amount (inclusive) |
| startDate | datetime | ❌ No | - | Start date for filtering (inclusive) |
| endDate | datetime | ❌ No | - | End date for filtering (inclusive) |

#### Response: `200 OK`
```json
{
  "data": [
    {
      "id": 50,
      "customerName": "Aria Morris",
      "amount": 456.78,
      "status": "Processing",
      "orderDate": "2026-02-08T00:00:00Z",
      "createdAt": "2026-02-08T14:23:00Z",
      "updatedAt": null
    },
    {
      "id": 49,
      "customerName": "Zara Phillips",
      "amount": 789.12,
      "status": "Completed",
      "orderDate": "2026-02-07T00:00:00Z",
      "createdAt": "2026-02-07T10:15:00Z",
      "updatedAt": null
    }
    // ... more orders
  ],
  "page": 1,
  "limit": 10,
  "totalCount": 50,
  "totalPages": 5,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

#### Response Fields

| Field | Type | Description |
|-------|------|-------------|
| data | array | Array of order objects |
| page | integer | Current page number |
| limit | integer | Items per page |
| totalCount | integer | Total number of orders matching filters |
| totalPages | integer | Total number of pages |
| hasNextPage | boolean | Whether there's a next page |
| hasPreviousPage | boolean | Whether there's a previous page |

#### Error Responses

**`400 Bad Request`** - Invalid parameters
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Page number must be greater than or equal to 1"
}
```

---

### 4. Update Order

**`PUT /api/orders/{id}`**

Updates an existing order completely (full update).

#### Path Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| id | integer | ✅ Yes | Order ID to update |

#### Request Headers
```
Content-Type: application/json
```

#### Request Body
```json
{
  "customerName": "John Doe Updated",
  "amount": 299.99,
  "status": "Processing",
  "orderDate": "2026-02-09T10:30:00Z"
}
```

#### Response: `200 OK`
```json
{
  "id": 1,
  "customerName": "John Doe Updated",
  "amount": 299.99,
  "status": "Processing",
  "orderDate": "2026-02-09T10:30:00Z",
  "createdAt": "2026-02-09T10:30:00Z",
  "updatedAt": "2026-02-09T15:45:30Z"
}
```

#### Error Responses

**`404 Not Found`** - Order doesn't exist

---

### 5. Delete Order

**`DELETE /api/orders/{id}`**

Permanently deletes an order.

#### Path Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| id | integer | ✅ Yes | Order ID to delete |

#### Response: `204 No Content`
Empty response body on success.

#### Error Responses

**`404 Not Found`** - Order doesn't exist

---

## 💡 Usage Examples

### Example 1: Basic Pagination

Get the first page with 10 orders:

```bash
curl -X GET "https://localhost:5001/api/orders?page=1&limit=10" -k
```

### Example 2: Filter by Status

Get all completed orders:

```bash
curl -X GET "https://localhost:5001/api/orders?status=Completed&page=1&limit=20" -k
```

### Example 3: Filter by Amount Range

Get orders between $500 and $1000:

```bash
curl -X GET "https://localhost:5001/api/orders?minAmount=500&maxAmount=1000" -k
```

### Example 4: Filter by Date Range

Get orders from February 2026:

```bash
curl -X GET "https://localhost:5001/api/orders?startDate=2026-02-01&endDate=2026-02-28" -k
```

### Example 5: Complex Filter

Get completed orders over $300 in February 2026:

```bash
curl -X GET "https://localhost:5001/api/orders?status=Completed&minAmount=300&startDate=2026-02-01&endDate=2026-02-28&page=1&limit=5" -k
```

### Example 6: Create a New Order

```bash
curl -X POST "https://localhost:5001/api/orders" \
  -H "Content-Type: application/json" \
  -d '{
    "customerName": "Sarah Williams",
    "amount": 175.50,
    "status": "Pending",
    "orderDate": "2026-02-09T10:30:00Z"
  }' -k
```

### Example 7: Update an Order

```bash
curl -X PUT "https://localhost:5001/api/orders/1" \
  -H "Content-Type: application/json" \
  -d '{
    "customerName": "Sarah Williams Updated",
    "amount": 199.99,
    "status": "Processing",
    "orderDate": "2026-02-09T10:30:00Z"
  }' -k
```

### Example 8: Delete an Order

```bash
curl -X DELETE "https://localhost:5001/api/orders/1" -k
```

### Example 9: Get Specific Order

```bash
curl -X GET "https://localhost:5001/api/orders/5" -k
```

### PowerShell Examples

For Windows PowerShell users:

```powershell
# Get orders
Invoke-RestMethod -Uri "https://localhost:5001/api/orders?page=1&limit=10" -Method Get -SkipCertificateCheck

# Create order
$body = @{
    customerName = "John Doe"
    amount = 150.50
    status = "Pending"
    orderDate = "2026-02-09T10:30:00Z"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/orders" -Method Post -Body $body -ContentType "application/json" -SkipCertificateCheck
```

## 🧪 Testing

### Running All Tests

Execute the complete test suite:

```bash
dotnet test OrdersAPI.Tests/OrdersAPI.Tests.csproj
```

Expected output:
```
Test summary: total: 16, failed: 0, succeeded: 16, skipped: 0
```

### Running Specific Tests

Run tests by pattern:

```bash
dotnet test --filter "FullyQualifiedName~CreateOrder"
```

### Test Coverage

The test suite includes 16 comprehensive tests covering:

| Category | Tests | Coverage |
|----------|-------|----------|
| **Create Operations** | 4 tests | Valid orders, validation (empty name, zero amount, null status) |
| **Read Operations** | 3 tests | Get by ID, not found scenarios, pagination |
| **Update Operations** | 3 tests | Valid updates, not found scenarios, validation |
| **Delete Operations** | 2 tests | Successful deletion, not found scenarios |
| **Filtering** | 2 tests | Status filtering, amount range filtering |
| **Pagination** | 2 tests | Page navigation, edge cases |

### Test Technologies

- **XUnit** - Testing framework
- **Moq** - Mocking framework for dependencies
- **FluentAssertions** - Readable assertions
- **EntityFrameworkCore.Sqlite** - SQLite in-memory mode for tests

### Writing New Tests

Tests are located in `OrdersAPI.Tests/OrdersControllerTests.cs`. Each test follows the AAA pattern:

```csharp
[Fact]
public async Task TestName_Scenario_ExpectedBehavior()
{
    // Arrange - Setup test data
    var input = new CreateOrderDto { ... };
    
    // Act - Execute the method
    var result = await _controller.CreateOrder(input);
    
    // Assert - Verify the outcome
    result.Should().BeOfType<CreatedAtActionResult>();
}
```

## 📁 Project Structure

```
OrdersAPI/
├── Controllers/
│   └── OrdersController.cs          # API endpoints and business logic
│
├── Data/
│   └── ApplicationDbContext.cs      # EF Core DbContext with 50 seeded orders
│
├── Models/
│   ├── Order.cs                     # Order entity model
│   ├── CreateOrderDto.cs            # DTO for create/update operations
│   └── PaginatedResult.cs           # Generic pagination response model
│
├── OrdersAPI.Tests/
│   ├── OrdersControllerTests.cs     # 16 unit tests for all operations
│   └── OrdersAPI.Tests.csproj       # Test project configuration
│
├── Properties/
│   └── launchSettings.json          # Launch profiles (HTTP/HTTPS ports)
│
├── appsettings.json                 # Application configuration
├── appsettings.Development.json     # Development-specific settings
├── Program.cs                       # Application entry point and configuration
├── OrdersAPI.csproj                 # Project file with dependencies
├── OrdersAPI.sln                    # Solution file
│
└── Documentation/
    ├── README.md                    # This file
    ├── API_EXAMPLES.md              # Detailed API usage examples
    ├── QUICKSTART.md                # Quick start guide
    └── TESTING.md                   # Testing documentation
```

### Key Files Explained

| File | Purpose |
|------|---------|
| **Program.cs** | Configures services, middleware, and database initialization |
| **OrdersController.cs** | Implements all CRUD operations and filtering logic |
| **ApplicationDbContext.cs** | Database context and seed data generation |
| **Order.cs** | Entity model with validation attributes |
| **PaginatedResult.cs** | Generic class for paginated API responses |

## ⚙️ Configuration

### Application Settings

Configuration is in `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### Port Configuration

Modify ports in `Properties/launchSettings.json`:

```json
{
  "applicationUrl": "https://localhost:5001;http://localhost:5000"
}
```

### Database Configuration

The application uses **SQLite** with a persistent database file (`orders.db`). The connection string is configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=orders.db"
  }
}
```

#### Switching to SQL Server (Optional)

To use SQL Server instead:

1. Install SQL Server package:
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

2. Update `Program.cs`:
```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

3. Update connection string in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=OrdersDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

4. Create and apply migrations:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

#### Database File Location

The SQLite database file (`orders.db`) is created in the application root directory on first run. To change the location, modify the connection string in `appsettings.json`.

### CORS Configuration (Optional)

To allow cross-origin requests, add to `Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// After building app
app.UseCors("AllowAll");
```

## 🔍 API Response Codes

| Code | Status | Description |
|------|--------|-------------|
| 200 | OK | Request successful, data returned |
| 201 | Created | Resource created successfully |
| 204 | No Content | Request successful, no data returned |
| 400 | Bad Request | Invalid input or validation error |
| 404 | Not Found | Resource not found |
| 500 | Internal Server Error | Server error (check logs) |

## 📝 Additional Resources

- **Detailed Examples**: See [API_EXAMPLES.md](API_EXAMPLES.md) for more examples with 50 seeded orders
- **Quick Start**: See [QUICKSTART.md](QUICKSTART.md) for a rapid setup guide
- **Testing Guide**: See [TESTING.md](TESTING.md) for testing documentation

## 🐛 Troubleshooting

### Issue: Port Already in Use

**Error**: `Failed to bind to address https://127.0.0.1:5001: address already in use`

**Solution**: Change the port in `Properties/launchSettings.json` or stop the process using that port:

```bash
# Windows
netstat -ano | findstr :5001
taskkill /PID <PID> /F

# Linux/Mac
lsof -ti:5001 | xargs kill -9
```

### Issue: Build Errors

**Error**: Compilation errors or missing dependencies

**Solution**:
```bash
dotnet clean
dotnet restore
dotnet build
```

### Issue: Test Failures

**Error**: Tests failing after changes

**Solution**:
```bash
# Clean test artifacts
dotnet clean
Remove-Item -Recurse -Force bin, obj, OrdersAPI.Tests\bin, OrdersAPI.Tests\obj

# Rebuild and test
dotnet build
dotnet test
```

### Issue: Swagger Not Loading

**Error**: Swagger UI shows 404 or doesn't load

**Solution**: Ensure you're running in Development mode and accessing the correct URL:
```
https://localhost:5001/swagger
```

## 📄 License

This project is created for educational and demonstration purposes.

## 🤝 Contributing

Contributions, issues, and feature requests are welcome!

## 📧 Support

For questions or issues, please open an issue in the repository.

---

**Built with ❤️ using ASP.NET Core 8.0**
