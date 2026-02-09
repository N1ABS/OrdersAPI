# Orders Management API - Testing Guide

## Test Suite Overview

The project includes **16 comprehensive test cases** across three categories:

### 1. CRUD Operations Tests (6 tests)

#### Test 1-3: Create Order
- ✅ **CreateOrder_WithValidData_ReturnsCreatedResult**: Validates successful order creation
- ✅ **CreateOrder_WithEmptyCustomerName_ReturnsBadRequest**: Tests validation for empty customer name
- ✅ **CreateOrder_WithZeroAmount_ReturnsBadRequest**: Tests validation for invalid amount

#### Test 4-5: Get Order
- ✅ **GetOrderById_WithValidId_ReturnsOrder**: Tests retrieving an existing order
- ✅ **GetOrderById_WithInvalidId_ReturnsNotFound**: Tests 404 response for non-existent order

#### Test 13-14: Update Order
- ✅ **UpdateOrder_WithValidData_ReturnsUpdatedOrder**: Validates order update functionality
- ✅ **UpdateOrder_WithInvalidId_ReturnsNotFound**: Tests update with invalid ID

#### Test 15-16: Delete Order
- ✅ **DeleteOrder_WithValidId_ReturnsNoContent**: Validates successful deletion
- ✅ **DeleteOrder_WithInvalidId_ReturnsNotFound**: Tests deletion with invalid ID

### 2. Pagination Tests (4 tests)

#### Test 6: Basic Pagination
- ✅ **GetOrders_WithDefaultPagination_ReturnsFirstPage**: Tests first page retrieval with metadata

#### Test 7: Page Navigation
- ✅ **GetOrders_WithSecondPage_ReturnsCorrectPage**: Tests navigation to second page

#### Test 8: Validation
- ✅ **GetOrders_WithInvalidPageNumber_ReturnsBadRequest**: Tests page number validation

### 3. Filtering Tests (4 tests)

#### Test 9: Status Filter
- ✅ **GetOrders_FilterByStatus_ReturnsFilteredResults**: Tests status-based filtering

#### Test 10: Amount Range Filter
- ✅ **GetOrders_FilterByAmountRange_ReturnsFilteredResults**: Tests min/max amount filtering

#### Test 11: Date Range Filter
- ✅ **GetOrders_FilterByDateRange_ReturnsFilteredResults**: Tests date range filtering

#### Test 12: Combined Filters
- ✅ **GetOrders_WithCombinedFilters_ReturnsFilteredAndPaginatedResults**: Tests multiple filters together

## Running Tests

### Run All Tests
```bash
cd OrdersAPI.Tests
dotnet test
```

### Run with Detailed Output
```bash
dotnet test --logger "console;verbosity=detailed"
```

### Run Specific Test
```bash
dotnet test --filter "FullyQualifiedName~CreateOrder_WithValidData"
```

### Run Tests by Category
```bash
# Run only pagination tests
dotnet test --filter "FullyQualifiedName~Pagination"

# Run only CRUD tests
dotnet test --filter "FullyQualifiedName~Create|Update|Delete"
```

### Generate Code Coverage
```bash
dotnet test /p:CollectCoverage=true
```

## Test Data

Each test runs in an isolated in-memory database with 5 pre-seeded test orders:
1. John Doe - $150.50 - Completed
2. Jane Smith - $299.99 - Processing
3. Bob Johnson - $75.25 - Pending
4. Alice Brown - $450.00 - Completed
5. Charlie Wilson - $125.75 - Cancelled

## Test Technologies

- **xUnit**: Test framework
- **FluentAssertions**: Readable assertions
- **Moq**: Mocking framework for logger
- **Microsoft.AspNetCore.Mvc.Testing**: Integration testing support
- **InMemory Database**: Isolated test database per test

## Expected Output

```
Starting test execution, please wait...
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    16, Skipped:     0, Total:    16, Duration: < 1s
```

## Test Coverage

The test suite covers:
- ✅ All HTTP status codes (200, 201, 204, 400, 404)
- ✅ Input validation
- ✅ Pagination logic and metadata
- ✅ All filter combinations
- ✅ Database operations
- ✅ Edge cases and error scenarios
