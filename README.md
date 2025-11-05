# User Management API

This is a simple User Management API built with ASP.NET Core for TechHive Solutions. The API allows HR and IT departments to manage user records efficiently through CRUD operations.

## Features

- CRUD operations for user management
- Middleware implementation for:
  - Logging (request/response logging)
  - Error handling (standardized error responses)
  - Authentication (token-based)
- Swagger UI for API documentation and testing

## Prerequisites

- .NET 9.0 SDK
- Visual Studio 2022 or VS Code

## Getting Started

1. Clone this repository
2. Navigate to the project directory
3. Run the following commands:

```bash
dotnet restore
dotnet run
```

The API will be available at:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger UI: https://localhost:5001/swagger

## API Endpoints

- GET /api/users - Get all users
- GET /api/users/{id} - Get a specific user
- POST /api/users - Create a new user
- PUT /api/users/{id} - Update an existing user
- DELETE /api/users/{id} - Delete a user

## Authentication

All endpoints require authentication using a Bearer token. Add the following header to your requests:

```
Authorization: Bearer your-secret-api-key-here
```

## Request/Response Examples

### Create User
POST /api/users
```json
{
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@techhive.com",
    "department": "IT"
}
```

### Response
```json
{
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "firstName": "John",
    "lastName": "Doe",
    "email": "john.doe@techhive.com",
    "department": "IT",
    "createdAt": "2025-11-05T10:00:00Z",
    "updatedAt": null
}
```

## Error Handling

The API returns standardized error responses in the following format:

```json
{
    "error": "Error message",
    "statusCode": 400,
    "details": "Detailed error information"
}
```

## Logging

All requests and responses are logged with the following information:
- HTTP Method
- Request Path
- Response Status Code
- Request/Response Timing

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request