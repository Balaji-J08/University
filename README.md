# University Management System

A complete university management system built with Angular (frontend) and .NET 8 (backend) with SQL Server database.

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                     Angular Frontend (Port 4200)             │
│  - Standalone Components                                     │
│  - Reactive Forms                                            │
│  - Route Guards & Authorization                              │
│  - Error & Auth Interceptors                                 │
└──────────────────┬──────────────────────────────────────────┘
                   │
                   │ HTTP Requests with JWT
                   │
┌──────────────────▼──────────────────────────────────────────┐
│               .NET 8 RESTful API (Port 5000)                 │
│  - Domain-Driven Design                                      │
│  - JWT + OAuth2 Authentication                               │
│  - Role-Based Access Control                                 │
│  - Global Exception Handling                                 │
│  - Swagger/OpenAPI Documentation                             │
│  - Entity Framework Core                                     │
└──────────────────┬──────────────────────────────────────────┘
                   │
                   │ SQL Queries
                   │
┌──────────────────▼──────────────────────────────────────────┐
│                   SQL Server Database                        │
│  - Normalized Schema                                         │
│  - Relationships & Constraints                               │
│  - Indexing for Performance                                  │
│  - Data Integrity                                            │
└─────────────────────────────────────────────────────────────┘
```

## Features

### Authentication & Authorization
- ✅ JWT Token-based Authentication
- ✅ OAuth2 Ready
- ✅ Role-Based Access Control (RBAC)
- ✅ Refresh Token Mechanism
- ✅ Password Hashing with BCrypt

### Roles & Permissions
- **Admin**: Full system access
- **Faculty**: Can manage courses and grades
- **DepartmentHead**: Can manage department operations
- **Student**: Can view courses and grades

### Key Modules
- **Users Management**: Admin, Faculty, Students
- **Departments**: Department management
- **Courses**: Course management and assignments
- **Enrollments**: Student course enrollments
- **Grades**: Grade management and tracking
- **Semesters**: Academic semester management

### Security Features
- Global Exception Handling
- Input Validation
- CORS Configuration
- Audit Logging with Serilog
- Password Security Best Practices
- JWT Token Expiration & Refresh

### API Documentation
- Swagger UI with JWT Authentication
- Full API Documentation
- Request/Response Examples

## Quick Start

See [SETUP_GUIDE.md](./SETUP_GUIDE.md) for complete setup instructions.

## Prerequisites

- .NET 8 SDK
- Node.js 18+
- SQL Server 2019+
- Angular CLI 17+

## Backend API Endpoints

### Authentication
- `POST /api/v1/auth/login` - Login user
- `POST /api/v1/auth/register` - Register new user
- `POST /api/v1/auth/refresh-token` - Refresh JWT token

### Students
- `GET /api/v1/students` - Get all students (Admin/Faculty)
- `GET /api/v1/students/{id}` - Get student details
- `POST /api/v1/students` - Create student (Admin)
- `PUT /api/v1/students/{id}` - Update student (Admin)
- `DELETE /api/v1/students/{id}` - Delete student (Admin)
- `GET /api/v1/students/{id}/enrollments` - Get student enrollments

### Courses
- `GET /api/v1/courses` - Get all courses
- `GET /api/v1/courses/{id}` - Get course details
- `POST /api/v1/courses` - Create course (Admin/Faculty)
- `PUT /api/v1/courses/{id}` - Update course (Admin/Faculty)
- `DELETE /api/v1/courses/{id}` - Delete course (Admin)

### Departments
- `GET /api/v1/departments` - Get all departments
- `GET /api/v1/departments/{id}` - Get department details
- `POST /api/v1/departments` - Create department (Admin)
- `PUT /api/v1/departments/{id}` - Update department (Admin)
- `DELETE /api/v1/departments/{id}` - Delete department (Admin)

### Enrollments
- `GET /api/v1/enrollments` - Get all enrollments
- `POST /api/v1/enrollments` - Create enrollment
- `PUT /api/v1/enrollments/{id}` - Update enrollment
- `DELETE /api/v1/enrollments/{id}` - Delete enrollment

## Error Handling

### Global Exception Handling
- 400: Bad Request (Validation errors)
- 401: Unauthorized (Authentication failed)
- 403: Forbidden (Authorization failed)
- 404: Not Found (Resource not found)
- 409: Conflict (Resource already exists)
- 500: Internal Server Error

## Security Best Practices

1. **Authentication**: JWT tokens with expiration and refresh mechanism
2. **Authorization**: Role-Based Access Control with policies
3. **Data Protection**: HTTPS, CORS, SQL injection prevention
4. **Logging**: Comprehensive logging with Serilog

## License

MIT License