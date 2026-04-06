using StudentManagement.Features.Data.Models;

namespace StudentManagement.Features.Repositories.Interface
{
    public interface IStudentRepository
    {
        Task<List<Students>> GetAllStudentAsync();
        
        Task<Students?> GetByIdAsync(int id);

        Task AddAsync(Students student);

        Task DeleteAsync(int id);

        Task UpdateAsync(Students student);
    }
}
