namespace APBD_Task10.DTOs;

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

public class StudentCourseDto
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime AssignedAt { get; set; }
}

public class AssignCourseDto
{
    public int CourseId { get; set; }
}
