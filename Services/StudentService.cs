using PersonalAccount.Models.Students;
using PersonalAccount.Repositories;

namespace PersonalAccount.Services
{
    public class StudentService(IStudentRepo<StudentModel> students) : IStudentService
    {
        public async Task<StudentModel?> GetByIdAsync(int id) =>
            await students.GetByIdAsync(id);

        public async Task UpdateByIdAsync(int id, StudentModel student)=>
            await students.UpdateByIdAsync(id, student);
        
    }
}
