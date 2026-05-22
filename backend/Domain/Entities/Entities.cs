using System.ComponentModel.DataAnnotations;

namespace UniversityAPI.Domain.Entities;

public class User
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    public int RoleId { get; set; }
    public Role? Role { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}

public class Role
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
}

public class Department
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(10)]
    public string Code { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public ICollection<Course> Courses { get; set; } = new List<Course>();
    public ICollection<Faculty> Faculty { get; set; } = new List<Faculty>();
}

public class Course
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(10)]
    public string Code { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public int Credits { get; set; }

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public int? FacultyId { get; set; }
    public Faculty? Faculty { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

public class Student
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string StudentId { get; set; } = string.Empty;

    public int UserId { get; set; }
    public User? User { get; set; }

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    [Range(1, 4)]
    public int CurrentSemester { get; set; } = 1;

    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}

public class Faculty
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string EmployeeId { get; set; } = string.Empty;

    public int UserId { get; set; }
    public User? User { get; set; }

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    [StringLength(100)]
    public string? Specialization { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime JoinDate { get; set; } = DateTime.UtcNow;

    public ICollection<Course> Courses { get; set; } = new List<Course>();
}

public class Semester
{
    public int Id { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public int Year { get; set; }

    [Range(1, 2)]
    public int SemesterNumber { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Enrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student? Student { get; set; }

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    public int SemesterId { get; set; }
    public Semester? Semester { get; set; }

    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

    public Grade? Grade { get; set; }

    public bool IsActive { get; set; } = true;
}

public class Grade
{
    public int Id { get; set; }

    public int EnrollmentId { get; set; }
    public Enrollment? Enrollment { get; set; }

    public decimal Score { get; set; }

    [StringLength(2)]
    public string GradePoint { get; set; } = string.Empty;

    public DateTime GradedAt { get; set; } = DateTime.UtcNow;

    public string? Comments { get; set; }
}