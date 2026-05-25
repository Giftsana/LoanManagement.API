# Loan Management REST API

Production style ASP.NET Core Web API built using C#, .NET, EF Core, SQL Server 
and JWT Authentication.

## Features

- ASP.NET Core Web API
- RESTful CRUD operations
- JWT Authentication & Authorization
- BCrypt password hashing
- Entity Framework Core
- SQL Server / LocalDB
- Code-First Migrations
- DTO pattern
- Async/Await APIs
- Data Validation
- OpenAPI
- Postman API Testing

---

# Tech Stack

- C#
- ASP.NET Core
- Entity Framework Core
- SQL Server
- JWT Bearer Authentication
- BCrypt.Net
- OpenAPI
- Postman

---

# Project Structure

```text
Controllers/
DTOs/
Data/
Models/
Migrations/
```
---

# Authentication Flow

1. User registers account
2. Password is hashed using BCrypt
3. User logs in
4. API generates JWT token
5. Protected endpoints require Bearer token

---

# API Endpoints

## Authentication

### Register

```http
POST /api/auth/register
```

### Login

```http
POST /api/auth/login
```

---

## Loans

### Get All Loans

```http
GET /api/loans
```

### Get Loan By Id

```http
GET /api/loans/{id}
```

### Create Loan

```http
POST /api/loans
```

### Update Loan

```http
PUT /api/loans/{id}
```

### Delete Loan

```http
DELETE /api/loans/{id}
```

---

# Running the Project

## Clone repository

```bash
git clone <your-repository-url>
```

---

## Update connection string

Update:

```json
appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=LoanManagementDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

---

## Run migrations

Open Package Manager Console:

```powershell
Update-Database
```

---

# Security

- Passwords are securely hashed using BCrypt
- JWT Bearer authentication protects secured endpoints
- Unauthorized requests return HTTP 401

---

# HTTP Status Codes

| Status Code | Meaning |
|---|---|
| 200 | Success |
| 201 | Resource Created |
| 204 | Successful request with no response body |
| 400 | Bad Request |
| 401 | Unauthorized |
| 404 | Resource Not Found |

---

# Future Improvements

- Repository Pattern
- Service Layer
- Refresh Tokens
- Role-Based Authorization
- Global Exception Middleware
- Logging
- Docker Support
- Unit Testing

---

# Author

Giftsana Thomas