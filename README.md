# User Management API

A RESTful API built with ASP.NET Core 8.0 for managing users with in-memory database storage.

## Project Overview

This project is a complete backend API developed as part of the Microsoft Backend Development with .NET course. It demonstrates modern .NET development practices including dependency injection, Entity Framework Core, custom middleware, and comprehensive API documentation with Swagger.

## Features

- **CRUD Operations**: Full Create, Read, Update, and Delete operations for user management
- **In-Memory Database**: Uses Entity Framework Core with an in-memory database provider
- **Password Hashing**: Secure password storage using SHA256 hashing
- **Custom Middleware**: Request timing middleware that tracks execution time for each request
- **API Documentation**: Complete Swagger/OpenAPI documentation with detailed endpoint descriptions
- **Error Handling**: Comprehensive exception handling across all service layers
- **Dependency Injection**: Proper service registration and DI throughout the application

## Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Database**: Entity Framework Core In-Memory Database
- **API Documentation**: Swashbuckle (Swagger/OpenAPI)
- **Language**: C# 12
- **Authentication**: SHA256 password hashing

## Project Structure

```
UserManagementAPI/
├── src/
│   ├── Controllers/
│   │   └── UserController.cs          # API endpoints
│   ├── Models/
│   │   ├── User.cs                    # User entity model
│   │   └── UserDbContext.cs           # Entity Framework DbContext
│   ├── Services/
│   │   └── UserService.cs             # Business logic layer
│   ├── Middleware/
│   │   └── RequestTimingMiddleware.cs # Custom timing middleware
│   └── Utils/
│       └── Utils.cs                   # Utility functions (hashing, etc.)
├── Program.cs                          # Application entry point
├── appsettings.json                    # Configuration
└── UserManagementAPI.csproj            # Project file
```

## API Endpoints

### User Management

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/User` | Get all users |
| GET | `/api/User/{id}` | Get user by ID |
| POST | `/api/User` | Create a new user |
| PUT | `/api/User/{id}` | Update existing user |
| DELETE | `/api/User/{id}` | Delete user by ID |

### Health Check

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/health` | API health check |

## Setup and Installation

### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio Code or Visual Studio 2022

### Installation Steps

1. **Clone the repository**
   ```bash
   cd UserManagementAPI
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Access Swagger UI**
   - Navigate to: `https://localhost:5007/swagger`
   - The API will be running on `https://localhost:5007`

## Configuration Details

### Database Configuration

The application uses an in-memory database configured in `Program.cs`:

```csharp
builder.Services.AddDbContext<UserDbContext>(options =>
    options.UseInMemoryDatabase("UserDb")
);
```

### Service Registration

Services are registered for dependency injection:

```csharp
builder.Services.AddScoped<UserManagementApi.Services.UserService>();
```

### Swagger Configuration

Swagger is configured with XML documentation support:

```csharp
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "User Management API",
        Description = "An ASP.NET Core Web API for managing users",
    });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});
```

## Custom Middleware

### Request Timing Middleware

Tracks execution time for each request and adds an `X-Elapsed-Milliseconds` header to every response.

**Usage:**
```csharp
app.UseRequestTiming();
```

**Implementation:**
- Starts a stopwatch when a request begins
- Stops the stopwatch when the response is ready
- Adds the elapsed time to the response headers

## User Model

```csharp
public class User
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
}
```

## Security Features

- **Password Hashing**: All passwords are hashed using SHA256 before storage
- **No Plain Text Storage**: Passwords are never stored in plain text
- **Hash Utility Method**: Centralized password hashing in `Utils.cs`

## Error Handling

All service methods include comprehensive error handling:

- **Try-Catch Blocks**: All public service methods wrapped in try-catch
- **Validation**: Input validation for required fields
- **Logging**: Console logging for debugging
- **Proper HTTP Status Codes**: 200, 201, 204, 400, 404, 500

## Development Features

### Hot Reload

The project supports hot reload during development:
```bash
dotnet watch run
```

### Swagger UI

Full API documentation available at `/swagger` endpoint with:
- Endpoint descriptions
- Request/response models
- Response codes
- Try-it-out functionality

## What Was Implemented

This project was developed with assistance from GitHub Copilot, which helped with:

1. **Initial Project Setup**
   - Configured boilerplate code in `Program.cs`
   - Set up controllers, services, and middleware pipeline
   - Configured Swagger/OpenAPI documentation

2. **Database Configuration**
   - Implemented Entity Framework Core with in-memory database
   - Created `UserDbContext` for database operations
   - Registered DbContext for dependency injection

3. **User Service Layer**
   - Created `UserService` with all CRUD operations
   - Added comprehensive error handling and validation
   - Implemented try-catch blocks for all public methods
   - Optimized update method to only hash password when changed

4. **Controller Implementation**
   - Built RESTful `UserController` with proper HTTP verbs
   - Split GET endpoint into two separate methods (all users vs. single user)
   - Added proper response types and status codes
   - Implemented XML documentation comments for Swagger

5. **Custom Middleware**
   - Created `RequestTimingMiddleware` for performance tracking
   - Fixed header issues with `OnStarting` callback
   - Registered middleware in the pipeline

6. **Security Features**
   - Implemented password hashing utility using SHA256
   - Integrated hashing into create and update operations

7. **API Documentation**
   - Added XML comments to all endpoints
   - Configured Swagger to display descriptions and examples
   - Enabled XML documentation generation in project file
   - Added detailed response code documentation

8. **Dependency Injection**
   - Registered `UserService` for DI
   - Explained .NET DI patterns similar to Spring Boot/Quarkus

9. **Troubleshooting & Fixes**
   - Fixed Entity Framework package version compatibility
   - Resolved middleware header issues
   - Fixed Swagger endpoint visibility issues
   - Removed problematic `[Description]` attributes

## Testing the API

### Using Swagger UI

1. Navigate to `https://localhost:5007/swagger`
2. Expand any endpoint
3. Click "Try it out"
4. Fill in the required parameters
5. Click "Execute"

### Using cURL

**Create a User:**
```bash
curl -X POST "https://localhost:5007/api/User" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "username": "johndoe",
    "email": "john@example.com",
    "passwordHash": "mypassword"
  }'
```

**Get All Users:**
```bash
curl -X GET "https://localhost:5007/api/User"
```

**Get User by ID:**
```bash
curl -X GET "https://localhost:5007/api/User/1"
```

## NuGet Packages

- `Microsoft.AspNetCore.OpenApi` (8.0.20)
- `Microsoft.EntityFrameworkCore.InMemory` (8.0.5)
- `Swashbuckle.AspNetCore` (6.6.2)

## Future Enhancements

Potential improvements for this API:

- Add authentication and authorization (JWT tokens)
- Implement proper logging framework (Serilog, NLog)
- Add input validation with FluentValidation
- Implement pagination for GET all users
- Add filtering and sorting capabilities
- Switch to a persistent database (SQL Server, PostgreSQL)
- Add unit and integration tests
- Implement API versioning
- Add rate limiting
- Docker containerization

## License

This project is part of a Microsoft learning course and is for educational purposes.

## Author

Developed as part of the Microsoft Backend Development with .NET course with assistance from GitHub Copilot.
