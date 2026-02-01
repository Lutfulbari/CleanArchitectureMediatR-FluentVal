using MediatR;
using SMS.Application.Interfaces;
using SMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SMS.Application.Commands
{
    public record UpdateStudentCommand(int id, Student Student) : IRequest<Student>;

    public class UpdateStudentCommandHandler(IStudentRepository studentRepository) : IRequestHandler<UpdateStudentCommand , Student>
    {
        public async Task<Student> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var studentToUpdate = request.Student;
            studentToUpdate.Id = request.id; // Ensure the ID is set correctly
            return await studentRepository.UpdateStudentAsync(request.id, request.Student);
        }
    

    }
}
