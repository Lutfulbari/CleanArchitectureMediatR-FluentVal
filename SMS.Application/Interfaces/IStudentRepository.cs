using SMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SMS.Application.Interfaces
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync();
        Task<Student> GetStudentByIdAsync(int id);
        Task<Student> AddStudentAsync(Student student);
        Task<Student> UpdateStudentAsync(Student student, int id);
        Task<string> DeleteStudentAsync(int id);
        Task<IEnumerable<Student>> GetStudentsAsync();
        Task<Student> UpdateStudentAsync(int id, Student student);
    }
}
