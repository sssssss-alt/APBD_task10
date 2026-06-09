using APBD_Task10.Data;
using APBD_Task10.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace APBD_Task10.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly InMemoryDb _db;

    public StudentsController(InMemoryDb db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_db.Students);

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var student = _db.Students.FirstOrDefault(s => s.Id == id);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpPost]
    public IActionResult Create([FromBody] StudentDto dto)
    {
        dto.Id = _db.Students.Count > 0 ? _db.Students.Max(s => s.Id) + 1 : 1;
        _db.Students.Add(dto);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpGet("{id:int}/courses")]
    public IActionResult GetCourses(int id)
    {
        if (!_db.Students.Any(s => s.Id == id)) return NotFound();
        var courseIds = _db.StudentCourses.Where(sc => sc.StudentId == id).Select(sc => sc.CourseId);
        var courses = _db.Courses.Where(c => courseIds.Contains(c.Id));
        return Ok(courses);
    }

    [HttpPost("{id:int}/courses")]
    public IActionResult AssignCourse(int id, [FromBody] AssignCourseDto dto)
    {
        if (!_db.Students.Any(s => s.Id == id)) return NotFound("Student not found.");
        if (!_db.Courses.Any(c => c.Id == dto.CourseId)) return BadRequest("Course not found.");

        _db.StudentCourses.Add(new StudentCourseDto
        {
            StudentId = id,
            CourseId = dto.CourseId,
            AssignedAt = DateTime.UtcNow
        });

        return Ok();
    }
}
