
# Product API

## Overview

Product API is an ASP.NET Core Web API developed using C# and .NET 10. It provides RESTful endpoints to manage product information using HTTP methods such as GET, POST, PUT, PATCH, and DELETE.

The API stores product data in a JSON file for persistent storage.

## Technologies Used

- C#
- ASP.NET Core Web API
- .NET 10
- REST API
- JSON
- Postman
- Visual Studio Code
- Git and GitHub

## Project Structure

```text
ProductApi/
├── Controllers/
│   └── ProductsController.cs
├── Data/
│   └── products.json
├── Middleware/
│   └── ExceptionMiddleware.cs
├── Models/
│   ├── Product.cs
│   ├── ProductRequest.cs
│   ├── ProductPatchRequest.cs
│   └── ErrorResponse.cs
├── Services/
│   └── ProductService.cs
├── Program.cs
├── appsettings.json
├── ProductApi.csproj
├── .gitignore
└── README.md
```

## Features

- Retrieve all products
- Retrieve a product by ID
- Create a new product
- Update an entire product
- Partially update a product
- Delete a product
- JSON file-based data storage
- Input validation
- SKU duplicate checking
- Bearer token authentication
- Authorization and access control
- Exception handling middleware
- HTTP status code handling

## HTTP Methods

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | Retrieve all products |
| GET | `/api/products/{id}` | Retrieve product by ID |
| POST | `/api/products` | Create a product |
| PUT | `/api/products/{id}` | Update entire product |
| PATCH | `/api/products/{id}` | Partially update product |
| DELETE | `/api/products/{id}` | Delete product |

## HTTP Status Codes

| Status Code | Description |
|-------------|-------------|
| 200 OK | Request successful |
| 201 Created | Product created successfully |
| 204 No Content | Product deleted successfully |
| 400 Bad Request | Invalid request data |
| 401 Unauthorized | Missing or invalid authorization token |
| 403 Forbidden | Access denied |
| 404 Not Found | Product not found |
| 409 Conflict | Duplicate SKU |
| 500 Internal Server Error | Unexpected server error |

## Sample JSON Input

### Create Product

```json
{
  "name": "Laptop",
  "category": "Electronics",
  "price": 55000,
  "sku": "LAP001"
}
```

## Authentication

The API uses Bearer Token authentication.

| Token | Permission |
|-------|------------|
| `admin-token` | Full access |
| `user-token` | Access except DELETE |

Add the token in Postman:

Authorization → Bearer Token

## Data Storage

Product data is stored in:

```text
Data/products.json
```

The API reads and writes product data to the JSON file. The data remains available after restarting the application.

## How to Run the Project

### 1. Clone the Repository

```bash
git clone https://github.com/your-username/ProductApi.git
```

### 2. Navigate to the Project Folder

```bash
cd ProductApi
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Build the Project

```bash
dotnet build
```

### 5. Run the API

```bash
dotnet run
```

The API runs at:

```text
http://localhost:5000
```

## Testing

The API endpoints can be tested using Postman.

Base URL:

```text
http://localhost:5000/api/products
```

Test the GET, POST, PUT, PATCH, and DELETE methods and verify the corresponding HTTP status codes.

## Learning Objectives

- Understand HTTP methods and REST API design
- Implement CRUD operations
- Work with JSON serialization and deserialization
- Understand HTTP status codes
- Implement authentication and authorization
- Test REST APIs using Postman
- Organize an ASP.NET Core Web API using controllers, models, services, and middleware

## Author

Kavipriya K
