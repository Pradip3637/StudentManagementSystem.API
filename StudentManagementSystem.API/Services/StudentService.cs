using StudentManagementSystem.API.DTOs;
using StudentManagementSystem.API.Exceptions;
using StudentManagementSystem.API.Models;
using StudentManagementSystem.API.Repositories;

namespace StudentManagementSystem.API.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository repository, ILogger<StudentService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
        {
            _logger.LogInformation("Fetching all students");
            var students = await _repository.GetAllAsync();
            return students.Select(MapToDto);
        }

        public async Task<StudentDto> GetStudentByIdAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Student with Id {id} was not found");
            return MapToDto(student);
        }

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto dto)
        {
            var existing = await _repository.GetByEmailAsync(dto.Email);
            if (existing != null)
                throw new BadRequestException($"A student with email '{dto.Email}' already exists");

            var student = new Student
            {
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim(),
                Age = dto.Age,
                Course = dto.Course.Trim(),
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddAsync(student);
            _logger.LogInformation("Created student {StudentId} - {Email}", created.Id, created.Email);
            return MapToDto(created);
        }

        public async Task<StudentDto> UpdateStudentAsync(int id, UpdateStudentDto dto)
        {
            var student = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Student with Id {id} was not found");

            var existingWithEmail = await _repository.GetByEmailAsync(dto.Email);
            if (existingWithEmail != null && existingWithEmail.Id != id)
                throw new BadRequestException($"Another student already uses email '{dto.Email}'");

            student.Name = dto.Name.Trim();
            student.Email = dto.Email.Trim();
            student.Age = dto.Age;
            student.Course = dto.Course.Trim();

            await _repository.UpdateAsync(student);
            _logger.LogInformation("Updated student {StudentId}", id);
            return MapToDto(student);
        }

        public async Task DeleteStudentAsync(int id)
        {
            var student = await _repository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Student with Id {id} was not found");

            await _repository.DeleteAsync(student);
            _logger.LogInformation("Deleted student {StudentId}", id);
        }

        private static StudentDto MapToDto(Student s) => new()
        {
            Id = s.Id,
            Name = s.Name,
            Email = s.Email,
            Age = s.Age,
            Course = s.Course,
            CreatedDate = s.CreatedDate
        };
    }
}