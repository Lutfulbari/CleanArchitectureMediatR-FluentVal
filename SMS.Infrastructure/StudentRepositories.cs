using Microsoft.EntityFrameworkCore;
using SMS.Application.Interfaces;
using SMS.Core.Entities;
using SMS.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SMS.Infrastructure
{
    public class StudentRepositories (ApplicationDbContext context) : IStudentRepository
    {
   

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await context.Students.ToListAsync();
        }
        public async Task<Student> GetStudentByIdAsync(int id)
        {
            return await context.Students.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Student> AddStudentAsync(Student student)
        {
            context.Students.Add(student);
            await context.SaveChangesAsync();
            return student;
        }

        public async Task<Student> UpdateStudentAsync(Student student, int id)
        {
            var Data = await context.Students.FirstOrDefaultAsync(x => x.Id == id);
            
            if (Data is not null)
            {
                Data.Name = student.Name;
                Data.Class = student.Class;
                Data.FatherName = student.FatherName;
                Data.MotherName = student.MotherName;
                context.Students.Update(Data);        
            }
            await context.SaveChangesAsync();
            return student;
        }

        public async Task<string> DeleteStudentAsync(int id)
        {
            var Data = await context.Students.FirstOrDefaultAsync(x => x.Id == id);
           
            context.Students.Remove(Data);
            await context.SaveChangesAsync();   
            return "Student is Deleted Successfuly!";   
        }

        public Task<IEnumerable<Student>> GetStudentsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Student> UpdateStudentAsync(int id, Student student)
        {
            throw new NotImplementedException();
        }
    }
}
