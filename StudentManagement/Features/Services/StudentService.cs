using StudentManagement.Features.Data.Models;
using StudentManagement.Features.Repositories.Interface;

namespace StudentManagement.Features.Services
{
    public class StudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo; 
        }
        public Task<List<Students>> GetStudent() => _repo.GetAllStudentAsync();
        public Task<Students?> GetStudentById(int id) => _repo.GetByIdAsync(id);

        public Task AddStudent(Students student) => _repo.AddAsync(student);

        public Task UpdateStudent(Students student) => _repo.UpdateAsync(student);

        public Task DeleteStudent(int id) => _repo.DeleteAsync(id);
    }
}
