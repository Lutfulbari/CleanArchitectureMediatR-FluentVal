using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SMS.Application.Interfaces;
using SMS.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SMS.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
        {
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer("Server=LutfulBari;Database=SMS;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;"));
            // Register core services here
             
            services.AddScoped<IStudentRepository, StudentRepositories>();

            return services;
        }

    }
}
