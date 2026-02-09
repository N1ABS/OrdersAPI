# API Examples with 50 Seeded Orders

This document provides example requests and responses using the 50 pre-seeded orders in the database.

## Example 1: Basic Pagination

### Request
```http
GET /api/orders?page=1&limit=10
```

### Response (200 OK)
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
    // ... 9 more orders (newest first)
  ],
  "page": 1,
  "limit": 10,
  "totalCount": 50,
  "totalPages": 5,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

## Example 2: Navigate to Last Page

### Request
```http
GET /api/orders?page=5&limit=10
```

### Response (200 OK)
```json
{
  "data": [
    // Last 10 orders (oldest orders)
  ],
  "page": 5,
  "limit": 10,
  "totalCount": 50,
  "totalPages": 5,
  "hasNextPage": false,
  "hasPreviousPage": true
}
```

## Example 3: Filter by Status

### Request
```http
GET /api/orders?status=Completed&page=1&limit=5
```

### Response (200 OK)
```json
{
  "data": [
    {
      "id": 45,
      "customerName": "Lily Campbell",
      "amount": 234.56,
      "status": "Completed",
      "orderDate": "2026-02-05T00:00:00Z",
      "createdAt": "2026-02-05T11:30:00Z",
      "updatedAt": null
    },
    // ... 4 more completed orders
  ],
  "page": 1,
  "limit": 5,
  "totalCount": 15,  // ~30% of 50 orders are Completed
  "totalPages": 3,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

## Example 4: Filter by Amount Range

### Request
```http
GET /api/orders?minAmount=500&maxAmount=1000&page=1&limit=20
```

### Response (200 OK)
```json
{
  "data": [
    {
      "id": 23,
      "customerName": "Matthew Harris",
      "amount": 789.45,
      "status": "Processing",
      "orderDate": "2026-01-25T00:00:00Z",
      "createdAt": "2026-01-25T09:15:00Z",
      "updatedAt": null
    },
    {
      "id": 12,
      "customerName": "Isabella Taylor",
      "amount": 567.89,
      "status": "Completed",
      "orderDate": "2026-01-18T00:00:00Z",
      "createdAt": "2026-01-18T16:45:00Z",
      "updatedAt": null
    }
    // ... more orders with amounts between $500-$1000
  ],
  "page": 1,
  "limit": 20,
  "totalCount": 12,  // Orders with amount >= 500 and <= 1000
  "totalPages": 1,
  "hasNextPage": false,
  "hasPreviousPage": false
}
```

## Example 5: Filter by Date Range

### Request
```http
GET /api/orders?startDate=2026-01-01&endDate=2026-01-31
```

### Response (200 OK)
```json
{
  "data": [
    // All orders from January 2026
  ],
  "page": 1,
  "limit": 10,
  "totalCount": 25,  // Approximately half of orders from January
  "totalPages": 3,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

## Example 6: Combined Filters

### Request
```http
GET /api/orders?status=Completed&minAmount=100&maxAmount=500&startDate=2026-01-15&endDate=2026-02-09&page=1&limit=10
```

### Response (200 OK)
```json
{
  "data": [
    {
      "id": 45,
      "customerName": "Lily Campbell",
      "amount": 234.56,
      "status": "Completed",
      "orderDate": "2026-02-05T00:00:00Z",
      "createdAt": "2026-02-05T11:30:00Z",
      "updatedAt": null
    },
    {
      "id": 38,
      "customerName": "Scarlett Carter",
      "amount": 455.67,
      "status": "Completed",
      "orderDate": "2026-01-28T00:00:00Z",
      "createdAt": "2026-01-28T13:20:00Z",
      "updatedAt": null
    }
    // ... more matching orders
  ],
  "page": 1,
  "limit": 10,
  "totalCount": 8,  // Orders matching ALL criteria
  "totalPages": 1,
  "hasNextPage": false,
  "hasPreviousPage": false
}
```

## Example 7: Filter by Recent Orders (Last 7 Days)

### Request
```http
GET /api/orders?startDate=2026-02-02&endDate=2026-02-09
```

### Response (200 OK)
```json
{
  "data": [
    // Orders from the last 7 days
  ],
  "page": 1,
  "limit": 10,
  "totalCount": 7,  // Recent orders
  "totalPages": 1,
  "hasNextPage": false,
  "hasPreviousPage": false
}
```

## Example 8: Get All Pending Orders

### Request
```http
GET /api/orders?status=Pending&page=1&limit=100
```

### Response (200 OK)
```json
{
  "data": [
    // All pending orders
  ],
  "page": 1,
  "limit": 100,
  "totalCount": 13,  // ~25% of 50 orders are Pending
  "totalPages": 1,
  "hasNextPage": false,
  "hasPreviousPage": false
}
```

## Example 9: High-Value Orders Only

### Request
```http
GET /api/orders?minAmount=800
```

### Response (200 OK)
```json
{
  "data": [
    {
      "id": 33,
      "customerName": "David Scott",
      "amount": 987.65,
      "status": "Processing",
      "orderDate": "2026-01-12T00:00:00Z",
      "createdAt": "2026-01-12T10:00:00Z",
      "updatedAt": null
    },
    {
      "id": 23,
      "customerName": "Matthew Harris",
      "amount": 856.43,
      "status": "Completed",
      "orderDate": "2026-01-20T00:00:00Z",
      "createdAt": "2026-01-20T15:30:00Z",
      "updatedAt": null
    }
    // ... more high-value orders
  ],
  "page": 1,
  "limit": 10,
  "totalCount": 5,
  "totalPages": 1,
  "hasNextPage": false,
  "hasPreviousPage": false
}
```

## Example 10: Cancelled Orders with Details

### Request
```http
GET /api/orders?status=Cancelled
```

### Response (200 OK)
```json
{
  "data": [
    // All cancelled orders
  ],
  "page": 1,
  "limit": 10,
  "totalCount": 10,  // ~20% of 50 orders are Cancelled
  "totalPages": 1,
  "hasNextPage": false,
  "hasPreviousPage": false
}
```

## Statistics from 50 Seeded Orders

- **Total Orders**: 50
- **Status Distribution**:
  - Completed: ~15 orders (30%)
  - Processing: ~13 orders (25%)
  - Pending: ~12 orders (25%)
  - Cancelled: ~10 orders (20%)
- **Amount Range**: $10.00 to $1000.00
- **Date Range**: Last 60 days from current date
- **Average Order Value**: ~$500

## Testing Pagination Edge Cases

### Empty Result
```http
GET /api/orders?status=Invalid&page=1&limit=10
```
Returns empty data array with totalCount: 0

### Large Page Number
```http
GET /api/orders?page=100&limit=10
```
Returns empty data array (beyond available pages)

### Maximum Limit
```http
GET /api/orders?page=1&limit=100
```
Returns all 50 orders in one response

### Minimum Limit
```http
GET /api/orders?page=1&limit=1
```
Returns 1 order per page, 50 total pages
