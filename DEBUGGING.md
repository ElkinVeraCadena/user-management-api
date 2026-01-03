# Debugging & Issue Resolution Log

This document summarizes the main debugging processes and solutions applied during the development of the User Management API project, with the assistance of GitHub Copilot.

## Common Issues Encountered & Solutions

### 1. Entity Framework Core Package Compatibility
- **Issue:**
  - Error: `The type or namespace name 'EntityFrameworkCore' does not exist in the namespace 'Microsoft' (are you missing an assembly reference?)`
  - Cause: Attempted to install a version of `Microsoft.EntityFrameworkCore.InMemory` that was not compatible with .NET 8.0.
- **Solution:**
  - Installed the correct version: `dotnet add package Microsoft.EntityFrameworkCore.InMemory --version 8.0.5`
  - Verified the package reference in the `.csproj` file.

### 2. Dependency Injection Not Registered
- **Issue:**
  - Error: `Unable to resolve service for type 'UserManagementApi.Services.UserService' while attempting to activate 'UserManagementApi.Controllers.UserController'.`
  - Cause: `UserService` was not registered in the DI container.
- **Solution:**
  - Added: `builder.Services.AddScoped<UserManagementApi.Services.UserService>();` in `Program.cs`.

### 3. Swagger Not Displaying Endpoints
- **Issue:**
  - Only the `/health` endpoint appeared in Swagger UI; User endpoints were missing.
  - Cause: Use of `[ApiExplorerSettings(GroupName = ...)]` and `[Description]` attributes without proper Swagger group configuration.
- **Solution:**
  - Removed `[ApiExplorerSettings]` and `[Description]` attributes from controller methods.
  - Used XML documentation comments for endpoint descriptions.
  - Enabled XML documentation in `.csproj` and Swagger configuration.

### 4. Middleware Header Modification Error
- **Issue:**
  - Error: `Headers are read-only, response has already started.`
  - Cause: Attempted to add a header after the response had started in custom middleware.
- **Solution:**
  - Used `context.Response.OnStarting` to safely add headers before the response is sent.

### 5. Optional Route Parameter Not Working in Swagger
- **Issue:**
  - Swagger required the `id` parameter for `/api/User/{id}` even though it was marked as optional.
  - Cause: Swagger treats route parameters as required if present in the route template.
- **Solution:**
  - Split the endpoint into two: one for all users (`GET /api/User`), one for a single user (`GET /api/User/{id}`).

### 6. Password Hashing and Security
- **Issue:**
  - Needed to securely store user passwords.
- **Solution:**
  - Implemented SHA256 hashing in `Utils.cs` and integrated it into user creation and update processes.

### 7. Error Handling and Validation
- **Issue:**
  - Needed robust error handling and input validation in service methods.
- **Solution:**
  - Wrapped all public service methods in try-catch blocks.
  - Added input validation and meaningful error messages.

## Debugging Process & Copilot's Role

- **Error Diagnosis:**
  - Copilot analyzed error messages and stack traces to quickly identify root causes.
- **Automated Fixes:**
  - Provided precise code changes (e.g., correct NuGet package versions, DI registration, middleware fixes).
- **Best Practices:**
  - Suggested .NET idiomatic solutions (e.g., XML comments for Swagger, OnStarting for headers).
- **Refactoring:**
  - Helped refactor endpoints and service methods for clarity, maintainability, and Swagger compatibility.
- **Documentation:**
  - Guided the addition of XML documentation and project configuration for full API documentation.
- **Continuous Guidance:**
  - Provided explanations for each fix and the reasoning behind .NET Core conventions.

## Lessons Learned

- Always match NuGet package versions to your .NET SDK version.
- Register all services for dependency injection in `Program.cs`.
- Use XML comments for Swagger documentation, not `[Description]` attributes.
- Add custom headers in middleware using `OnStarting` to avoid runtime errors.
- Split endpoints for optional route parameters to avoid Swagger issues.
- Always validate and hash sensitive data like passwords.
- Use try-catch and input validation in all service methods for robust error handling.

---

This log provides a reference for future debugging and highlights the value of using GitHub Copilot for rapid, accurate .NET development troubleshooting.
