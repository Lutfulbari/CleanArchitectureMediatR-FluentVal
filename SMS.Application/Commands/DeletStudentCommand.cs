using MediatR;
using SMS.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SMS.Application.Commands
{
    public record DeleteStudentCommand(int id) : IRequest<string>;
    public class DeletStudentCommandHandler (IStudentRepository studentRepository) : IRequestHandler<DeleteStudentCommand, string>
    {
        public async Task<string> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            return await  studentRepository.DeleteStudentAsync(request.id);
        }
    }
}
