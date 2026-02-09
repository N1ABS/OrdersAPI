# Quick Start Guide

This guide will help you get the Orders Management API up and running in minutes.

## Prerequisites Check

Before starting, verify you have .NET 8.0 SDK installed:

```powershell
dotnet --version
```

Expected output: `8.0.x` or higher

If not installed, download from: https://dotnet.microsoft.com/download/dotnet/8.0

## Step 1: Restore Dependencies

```powershell
cd e:\OrdersAPI
dotnet restore
```

Expected output:
```
Determining projects to restore...
Restored e:\OrdersAPI\OrdersAPI.csproj (in Xms).
```

## Step 2: Build the Project

```powershell
dotnet build
```

Expected output:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

## Step 3: Run the Tests

```powershell
cd OrdersAPI.Tests
dotnet test
```

Expected output:
```
Passed!  - Failed:     0, Passed:    16, Skipped:     0, Total:    16
```

## Step 4: Run the API

```powershell
cd ..
dotnet run
```

Expected output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

## Step 5: Test the API

### Option A: Using Swagger UI (Recommended)

1. Open your browser
2. Navigate to: https://localhost:5001/swagger
3. Try the endpoints interactively

### Option B: Using PowerShell

Open a new PowerShell terminal and test:

```powershell
# Get first page of orders
Invoke-RestMethod -Uri "http://localhost:5000/api/orders?page=1&limit=10" -Method GET | ConvertTo-Json

# Get completed orders only
Invoke-RestMethod -Uri "http://localhost:5000/api/orders?status=Completed" -Method GET | ConvertTo-Json

# Create a new order
$body = @{
    customerName = "Test User"
    amount = 99.99
    status = "Pending"
    orderDate = (Get-Date).ToString("yyyy-MM-ddTHH:mm:ssZ")
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/orders" -Method POST -Body $body -ContentType "application/json" | ConvertTo-Json
```

### Option C: Using cURL

```bash
# Get orders with pagination
curl "http://localhost:5000/api/orders?page=1&limit=10"

# Filter by status
curl "http://localhost:5000/api/orders?status=Completed"

# Create new order
curl -X POST "http://localhost:5000/api/orders" \
  -H "Content-Type: application/json" \
  -d '{"customerName":"Test User","amount":99.99,"status":"Pending","orderDate":"2026-02-09T10:00:00Z"}'
```

## Verify Everything is Working

### 1. Check Database Seeding

```http
GET http://localhost:5000/api/orders?page=1&limit=50
```

You should see 50 pre-seeded orders in the response.

### 2. Test Pagination

```http
GET http://localhost:5000/api/orders?page=1&limit=10
```

Response should show:
- `totalCount: 50`
- `totalPages: 5`
- `hasNextPage: true`
- `hasPreviousPage: false`

### 3. Test Filtering

```http
GET http://localhost:5000/api/orders?status=Completed
```

Response should show only orders with status "Completed" (~15 orders).

### 4. Test CRUD Operations

**Create:**
```http
POST http://localhost:5000/api/orders
Content-Type: application/json

{
  "customerName": "New Customer",
  "amount": 199.99,
  "status": "Pending",
  "orderDate": "2026-02-09T10:00:00Z"
}
```

**Read:**
```http
GET http://localhost:5000/api/orders/51
```

**Update:**
```http
PUT http://localhost:5000/api/orders/51
Content-Type: application/json

{
  "customerName": "Updated Customer",
  "amount": 299.99,
  "status": "Processing",
  "orderDate": "2026-02-09T10:00:00Z"
}
```

**Delete:**
```http
DELETE http://localhost:5000/api/orders/51
```

## Project Structure Verification

Your directory should look like this:

```
e:\OrdersAPI\
├── Controllers\
│   └── OrdersController.cs
├── Data\
│   └── ApplicationDbContext.cs
├── Models\
│   ├── Order.cs
│   ├── CreateOrderDto.cs
│   └── PaginatedResult.cs
├── OrdersAPI.Tests\
│   ├── OrdersControllerTests.cs
│   └── OrdersAPI.Tests.csproj
├── Properties\
│   └── launchSettings.json
├── API_EXAMPLES.md
├── README.md
├── TESTING.md
├── QUICKSTART.md
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
├── OrdersAPI.csproj
└── .gitignore
```

## Common Issues

### Issue 1: Port Already in Use

**Error:** "Address already in use"

**Solution:** Change the port in `Properties/launchSettings.json` or kill the process using the port.

### Issue 2: Build Errors

**Error:** "The command could not be loaded"

**Solution:** Run `dotnet restore` again and ensure all NuGet packages are restored.

### Issue 3: Test Failures

**Error:** Tests fail unexpectedly

**Solution:** 
```powershell
cd OrdersAPI.Tests
dotnet clean
dotnet restore
dotnet test
```

## Next Steps

1. ✅ Explore the Swagger UI at https://localhost:5001/swagger
2. ✅ Review the [API Examples](API_EXAMPLES.md) for common use cases
3. ✅ Check the [Testing Guide](TESTING.md) for test details
4. ✅ Read the [README](README.md) for complete documentation

## Stopping the API

Press `Ctrl+C` in the terminal where the API is running.

## Development Tips

- **Auto-reload**: The API supports hot reload. Save changes to see them immediately.
- **Logging**: Check the console output for detailed request logs.
- **Database**: Data persists only while the API is running (in-memory database).
- **Swagger**: Use Swagger UI for interactive API testing.

## Support

If you encounter issues:
1. Check the console for error messages
2. Verify all dependencies are restored
3. Ensure .NET 8.0 SDK is properly installed
4. Review the error logs in the terminal output

Enjoy building with the Orders Management API! 🚀
