# University Management System - Setup Guide

## Prerequisites

Before starting, ensure you have installed:
- .NET 8 SDK (https://dotnet.microsoft.com/download/dotnet/8.0)
- Node.js 18+ (https://nodejs.org/)
- SQL Server 2019+ (or SQL Server Express)
- Angular CLI 17+ (`npm install -g @angular/cli@latest`)
- Git

## Backend Setup (.NET 8)

### Step 1: Navigate to Backend Directory
```bash
cd backend
```

### Step 2: Restore NuGet Packages
```bash
dotnet restore
```

### Step 3: Update Connection String

Edit `appsettings.json` and update the SQL Server connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=UniversityDB;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;Encrypt=true;TrustServerCertificate=true;"
}
```

**Options:**
- Local SQL Server: `Server=(local)` or `Server=.`
- SQL Server Express: `Server=.\SQLEXPRESS`
- Named Instance: `Server=SERVER_NAME\INSTANCE_NAME`
- Azure SQL: `Server=server.database.windows.net`

### Step 4: Create Database and Apply Migrations

```bash
# Create the database and apply all migrations
dotnet ef database update
```

This will create:
- UniversityDB database
- All required tables (Users, Roles, Students, Courses, etc.)
- Seed data (Admin, Faculty, Student roles and departments)

### Step 5: Run Backend

```bash
dotnet run
```

The backend will start on `https://localhost:5000`

**Access Swagger Documentation:**
- URL: `https://localhost:5000/swagger/index.html`

## Frontend Setup (Angular 17)

### Step 1: Navigate to Frontend Directory
```bash
cd ../frontend
```

### Step 2: Install Dependencies
```bash
npm install
```

This will install:
- Angular 17 framework
- Bootstrap 5
- ngx-toastr for notifications
- TypeScript

### Step 3: Update API URL (if needed)

Edit `src/environments/environment.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api/v1',  // Update if backend port differs
  jwtTokenKey: 'university_token',
  refreshTokenKey: 'university_refresh_token'
};
```

### Step 4: Run Frontend

```bash
npm start
```

The frontend will start on `http://localhost:4200`

## Testing the Application

### Default Credentials

After database migration, the following credentials are available:

**Admin Account:**
- Email: admin@university.com
- Password: Admin@123

**Faculty Account:**
- Email: faculty@university.com
- Password: Faculty@123

**Student Account:**
- Email: student@university.com
- Password: Student@123

> **Note:** These are sample credentials. Update them in production.

### Login Flow

1. Open `http://localhost:4200`
2. Click "Login"
3. Enter credentials
4. Click "Login" button
5. You'll be redirected to the dashboard

## Project Structure

### Backend Structure
```
backend/
├── Program.cs
├── appsettings.json
├── Presentation/Controllers/
├── Application/
│   ├── Interfaces/
│   ├── DTOs/
│   └── Common/Exceptions/
├── Infrastructure/
│   ├── Data/
│   └── Services/
├── Domain/Entities/
├── Middleware/
└── university-api.csproj
```

### Frontend Structure
```
frontend/
├── src/
│   ├── app/
│   │   ├── features/
│   │   │   ├── auth/
│   │   │   ├── students/
│   │   │   ├── courses/
│   │   │   └── dashboard/
│   │   ├── shared/
│   │   │   ├── services/
│   │   │   ├── interceptors/
│   │   │   ├── guards/
│   │   │   └── components/
│   │   └── app.routes.ts
│   └── environments/
└── package.json
```

## Key Features by Role

### Admin
- ✅ Full system access
- ✅ Manage users (create, update, delete)
- ✅ Manage departments
- ✅ Manage courses
- ✅ Manage students
- ✅ View all data

### Faculty
- ✅ View assigned courses
- ✅ Manage grades
- ✅ View enrolled students
- ✅ View course information

### Student
- ✅ View enrolled courses
- ✅ View grades
- ✅ View course details
- ✅ View personal information

## Troubleshooting

### Database Connection Error
```
Exception: Connection failed
```
**Solution:** Check SQL Server is running and connection string is correct

### Port 5000 already in use
```
Error: Failed to bind to address...
```
**Solution:** Change port in `Properties/launchSettings.json`

### CORS Error
```
Cross-Origin Request Blocked
```
**Solution:** Ensure backend CORS is properly configured

## Important Notes

⚠️ **Security Reminders for Production:**
1. Change JWT secret in `appsettings.json`
2. Use HTTPS only
3. Implement rate limiting
4. Add database backups
5. Use environment variables for sensitive data
6. Implement proper logging and monitoring
7. Add input validation on frontend and backend
8. Implement CSRF protection
9. Use parameterized queries (EF Core default)
10. Implement proper error handling