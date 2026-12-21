using EFCorePractice.Dto;
using EFCorePractice.Services.Students;
using Microsoft.AspNetCore.Mvc;

namespace EFCorePractice.Controllers
{
    [ApiController]
    [Route("student")]
    public class StudentController : ControllerBase
    {
        private readonly StudentService _studentService;

        public StudentController(StudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("list")]
        public async Task<ActionResult<List<StudentResDto>>> GetStudents()
        {
            var students = await _studentService.GetStudentsAsync();
            return Ok(students);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentResDto>> GetStudentById(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            return student is null ? NotFound() : Ok(student);
        }

        [HttpPost]
        public async Task<ActionResult<StudentResDto>> CreateStudent(StudentReqDto request)
        {
            var student = await _studentService.CreateStudentAsync(request);
            return CreatedAtAction(nameof(GetStudentById), new { id = student.StudentId }, student);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStudent(int id, StudentReqDto request)
        {
            var updated = await _studentService.UpdateStudentAsync(id, request);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var deleted = await _studentService.DeleteStudentAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
