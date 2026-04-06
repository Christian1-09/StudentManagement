using Microsoft.EntityFrameworkCore;
using StudentManagement.Features.Data;
using StudentManagement.Features.Data.Models;
using StudentManagement.Features.Repositories.Interface;

namespace StudentManagement.Features.Repositories.Implementations
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task AddAsync(Students student)
        {
            _context.Set<Students>().Add(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var studentId= await _context.Student.FindAsync(id);
            if (studentId != null) 
            {
                _context.Set<Students>().Remove(studentId);
                await _context.SaveChangesAsync();   
            }
        }

        public async Task<List<Students>> GetAllStudentAsync() => await _context.Student.ToListAsync();

        public async Task<Students?> GetByIdAsync(int id) => await _context.Student.FindAsync(id);
    
        
        public async Task UpdateAsync(Students student)
        {
            _context.Set<Students>().Update(student);
            await _context.SaveChangesAsync();
        }
    }
}
