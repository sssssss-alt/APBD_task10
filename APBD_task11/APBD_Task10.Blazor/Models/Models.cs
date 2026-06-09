using System.ComponentModel.DataAnnotations;

namespace APBD_task11.APBD_Task10.Blazor.Models;

public class StudentDto
{
    public int Id { get; set; }
    public string IndexNumber { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public int Semester { get; set; }
}

public class CourseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Ects { get; set; }
}

public class CreateStudentForm
{
    [Required(ErrorMessage = "Index number is required.")]
    public string IndexNumber { get; set; } = "";

    [Required(ErrorMessage = "First name is required.")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Last name is required.")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = "";

    [Range(1, 8, ErrorMessage = "Semester must be between 1 and 8.")]
    public int Semester { get; set; } = 1;
}

public class AssignCourseForm
{
    [Range(1, int.MaxValue, ErrorMessage = "Please select a course.")]
    public int CourseId { get; set; }
}
