using APBD_Task10.DTOs;

namespace APBD_Task10.Data;

public class InMemoryDb
{
    public List<StudentDto> Students { get; } = new()
    {
        new StudentDto { Id = 1, IndexNumber = "s12345", FirstName = "Anna", LastName = "Kowalska", Email = "anna@example.com", Semester = 3 },
        new StudentDto { Id = 2, IndexNumber = "s67890", FirstName = "Piotr", LastName = "Nowak", Email = "piotr@example.com", Semester = 5 },
        new StudentDto { Id = 3, IndexNumber = "s11111", FirstName = "Maria", LastName = "Wiśniewska", Email = "maria@example.com", Semester = 1 },
    };

    public List<CourseDto> Courses { get; } = new()
    {
        new CourseDto { Id = 1, Name = "Mathematics", Ects = 6 },
        new CourseDto { Id = 2, Name = "Databases", Ects = 5 },
        new CourseDto { Id = 3, Name = "Algorithms", Ects = 4 },
        new CourseDto { Id = 4, Name = "Operating Systems", Ects = 5 },
    };

    public List<StudentCourseDto> StudentCourses { get; } = new()
    {
        new StudentCourseDto { StudentId = 1, CourseId = 1, AssignedAt = DateTime.UtcNow.AddDays(-30) },
        new StudentCourseDto { StudentId = 1, CourseId = 2, AssignedAt = DateTime.UtcNow.AddDays(-20) },
        new StudentCourseDto { StudentId = 2, CourseId = 3, AssignedAt = DateTime.UtcNow.AddDays(-10) },
    };
}
