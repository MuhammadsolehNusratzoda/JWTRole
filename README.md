# 🔐 JWT Role Auth API

An ASP.NET Core 8 Web API with **JWT Bearer authentication**, **role-based authorization**, **structured Serilog logging**, and **custom middleware pipeline**.

---

## 🗂 Project Structure

```
JwtRoleAuthApi/
├── Controllers/
│   ├── AuthController.cs          # Register, Login, ChangePassword, Me
│   ├── UsersController.cs         # Admin-only CRUD for all users
│   └── RoleDemoControllers.cs     # AdminController, ManagerController, UserController
├── Data/
│   ├── AppDbContext.cs            # EF Core + Identity DbContext (SQLite)
│   └── DbSeeder.cs                # Seeds roles & default admin on startup
├── DTOs/
│   └── AuthDtos.cs                # LoginDto, RegisterDto, ChangePasswordDto,
│                                  # AuthResponseDto, UserDto, UpdateUserDto
├── Extensions/
│   ├── ServiceCollectionExtensions.cs  # AddIdentityServices, AddJwtAuthentication,
│   │                                   # AddApplicationServices, AddSwaggerWithJwt
│   └── MiddlewareExtensions.cs         # UseGlobalExceptionHandler, UseRequestLogging,
│                                       # UseUserContextLogging
├── Middleware/
│   ├── ExceptionHandlingMiddleware.cs  # Global unhandled exception → JSON error
│   ├── RequestLoggingMiddleware.cs     # Logs method/path/status/elapsed for every request
│   └── UserContextLoggingMiddleware.cs # Enriches logs with userId/email/roles after auth
├── Models/
│   ├── ApplicationUser.cs         # Custom IdentityUser with FirstName, LastName, etc.
│   ├── ApiResponse.cs             # Generic JSON envelope {success, message, data, errors}
│   └── UserRoles.cs               # Constants: Admin, Manager, User
├── Services/
│   ├── IJwtService.cs / JwtService.cs    # JWT token generation with role claims
│   └── IUserService.cs / UserService.cs  # User CRUD via UserManager
├── Logs/                          # Rolling daily log files (auto-created)
├── appsettings.json               # JWT config, Serilog min levels, DB connection
├── appsettings.Development.json   # Dev overrides (more verbose logging)
└── Program.cs                     # Entry point, pipeline, seeding
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run the API

```bash
cd JwtRoleAuthApi
dotnet restore
dotnet run
```

Open **http://localhost:5000** — Swagger UI loads automatically.

---

## 🔑 Default Credentials (seeded on first run)

| Role  | Email               | Password      |
|-------|---------------------|---------------|
| Admin | admin@example.com   | Admin@123456  |

---

## 📡 API Endpoints

### Auth (`/api/auth`)

| Method | Path                      | Auth Required | Description                        |
|--------|---------------------------|---------------|------------------------------------|
| POST   | `/api/auth/register`      | No            | Register + get JWT                 |
| POST   | `/api/auth/login`         | No            | Login + get JWT                    |
| POST   | `/api/auth/change-password` | Any role    | Change own password                |
| GET    | `/api/auth/me`            | Any role      | View own profile                   |

### Users (`/api/users`) — Admin only

| Method | Path              | Description              |
|--------|-------------------|--------------------------|
| GET    | `/api/users`      | List all users           |
| GET    | `/api/users/{id}` | Get user by ID           |
| PUT    | `/api/users/{id}` | Update user + roles      |
| DELETE | `/api/users/{id}` | Delete user              |

### Role Demo

| Method | Path                  | Required Role     |
|--------|-----------------------|-------------------|
| GET    | `/api/admin/dashboard`| Admin             |
| GET    | `/api/admin/health`   | Admin             |
| GET    | `/api/manager/report` | Admin or Manager  |
| GET    | `/api/user/profile`   | Any authenticated |
| GET    | `/api/user/public`    | None (anonymous)  |

---

## 🔐 Using JWT in Swagger

1. Call `POST /api/auth/login` with admin credentials.
2. Copy the `token` value from the response.
3. Click **Authorize** (🔒) in Swagger UI.
4. Enter: `Bearer <your-token>`.

---

## 📋 Register Request Example

```json
POST /api/auth/register
{
  "email": "manager@example.com",
  "password": "Pass@1234",
  "firstName": "John",
  "lastName": "Doe",
  "role": "Manager"
}
```

Valid roles: `Admin`, `Manager`, `User` (defaults to `User` if omitted).

---

## 🪵 Logging Architecture

### Serilog Sinks
| Sink    | Output                     | Notes                       |
|---------|----------------------------|-----------------------------|
| Console | Colored structured output  | Always on                   |
| File    | `Logs/log-YYYYMMDD.txt`   | Rotates daily, kept 30 days |

### Log Enrichers
- `FromLogContext` — scoped properties (UserId, Email, Roles added by middleware)
- `WithMachineName` — helpful in multi-node deployments
- `WithThreadId` — for async request tracing

### Custom Middleware Logging
| Middleware                      | What it logs                              |
|---------------------------------|-------------------------------------------|
| `ExceptionHandlingMiddleware`   | Unhandled exceptions with stack traces    |
| `RequestLoggingMiddleware`      | Every request: method, path, status, time |
| `UserContextLoggingMiddleware`  | Enriches scope with UserId/Email/Roles    |

---

## 🧪 Test Scenarios

| Scenario                              | Expected Response       |
|---------------------------------------|-------------------------|
| Login as Admin, call `/api/admin/*`   | ✅ 200 OK               |
| Login as Manager, call `/api/admin/*` | ❌ 403 Forbidden        |
| Login as User, call `/api/manager/*`  | ❌ 403 Forbidden        |
| No token, call any protected endpoint | ❌ 401 Unauthorized     |
| Invalid/expired token                 | ❌ 401 Unauthorized     |
| Any endpoint throws exception         | ❌ 500 JSON error body  |

---

## ⚙️ Configuration (`appsettings.json`)

```json
{
  "Jwt": {
    "Key": "SuperSecretKey_MustBe32CharactersLong!",
    "Issuer": "JwtRoleAuthApi",
    "Audience": "JwtRoleAuthApiUsers",
    "ExpiryInMinutes": 60
  }
}
```

> ⚠️ In production, store `Jwt:Key` in environment variables or Azure Key Vault — never in source control.
# JWTRole
