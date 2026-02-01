using MediatR;
using SMS.Application.Interfaces;
using SMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SMS.Application.Queries
{
    public record GetAllStudentsQuery() : IRequest<IEnumerable<Student>>;
    public class GetAllStudentsQueryHandler(IStudentRepository studentRepository) : IRequestHandler<GetAllStudentsQuery, IEnumerable<Student>>
    {
        public Task<IEnumerable<Student>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            return studentRepository.GetStudentsAsync();
        }
    }
}
