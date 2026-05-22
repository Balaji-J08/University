using Microsoft.Extensions.DependencyInjection;
using UniversityAPI.Application.Interfaces;
using UniversityAPI.Infrastructure.Services;

namespace UniversityAPI.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection RegisterDependencies(this IServiceCollection services)
    {
        // Authentication & Authorization Services
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IAuthService, AuthService>();

        // Domain Services
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IEnrollmentService, EnrollmentService>();

        return services;
    }
}