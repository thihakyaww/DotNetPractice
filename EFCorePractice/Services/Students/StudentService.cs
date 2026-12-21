using EFCorePractice.Dto;
using EFCorePractice.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCorePractice.Services.Students
{
    public class StudentService
    {
        private readonly SchoolDbContext _db;

        public StudentService(SchoolDbContext db)
        {
            _db = db;
        }

        public async Task<List<StudentResDto>> GetStudentsAsync()
        {
            return await _db.Students
                .AsNoTracking()
                .OrderBy(student => student.StudentId)
                .Select(student => ToResponse(student))
                .ToListAsync();
        }

        public async Task<StudentResDto?> GetStudentByIdAsync(int id)
        {
            var student = await _db.Students
                .AsNoTracking()
                .SingleOrDefaultAsync(student => student.StudentId == id);

            return student is null ? null : ToResponse(student);
        }

        public async Task<StudentResDto> CreateStudentAsync(StudentReqDto request)
        {
            var student = new Student
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Phone = request.Phone,
                DateOfBirth = request.DateOfBirth
            };

            _db.Students.Add(student);
            await _db.SaveChangesAsync();

            return ToResponse(student);
        }

        public async Task<bool> UpdateStudentAsync(int id, StudentReqDto request)
        {
            var student = await _db.Students.FindAsync(id);
            if (student is null)
            {
                return false;
            }

            student.FirstName = request.FirstName;
            student.LastName = request.LastName;
            student.Email = request.Email;
            student.Phone = request.Phone;
            student.DateOfBirth = request.DateOfBirth;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _db.Students.FindAsync(id);
            if (student is null)
            {
                return false;
            }

            _db.Students.Remove(student);
            await _db.SaveChangesAsync();
            return true;
        }

        private static StudentResDto ToResponse(Student student)
        {
            return new StudentResDto
            {
                StudentId = student.StudentId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                Phone = student.Phone,
                DateOfBirth = student.DateOfBirth
            };
        }
    }
}
