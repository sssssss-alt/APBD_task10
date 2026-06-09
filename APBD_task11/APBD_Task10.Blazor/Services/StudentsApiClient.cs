using System.Net.Http.Json;
using APBD_task11.APBD_Task10.Blazor.Models;

namespace APBD_task11.APBD_Task10.Blazor.Services;

public class StudentsApiClient
{
    private readonly HttpClient _http;

    public StudentsApiClient(HttpClient http)
    {
        _http = http;
    }

    public Task<List<StudentDto>?> GetStudentsAsync() =>
        _http.GetFromJsonAsync<List<StudentDto>>("/api/students");

    public Task<StudentDto?> GetStudentAsync(int id) =>
        _http.GetFromJsonAsync<StudentDto>($"/api/students/{id}");

    public async Task<StudentDto?> CreateStudentAsync(StudentDto dto)
    {
        var response = await _http.PostAsJsonAsync("/api/students", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StudentDto>();
    }

    public Task<List<CourseDto>?> GetCoursesAsync() =>
        _http.GetFromJsonAsync<List<CourseDto>>("/api/courses");

    public Task<List<CourseDto>?> GetStudentCoursesAsync(int studentId) =>
        _http.GetFromJsonAsync<List<CourseDto>>($"/api/students/{studentId}/courses");

    public async Task AssignCourseAsync(int studentId, int courseId)
    {
        var response = await _http.PostAsJsonAsync($"/api/students/{studentId}/courses", new { courseId });
        response.EnsureSuccessStatusCode();
    }
}
