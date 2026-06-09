using APBD_Task10.Data;
using Microsoft.AspNetCore.Mvc;

namespace APBD_Task10.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly InMemoryDb _db;

    public CoursesController(InMemoryDb db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_db.Courses);
}
