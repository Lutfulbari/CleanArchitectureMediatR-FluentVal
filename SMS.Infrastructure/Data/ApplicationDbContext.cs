using Microsoft.EntityFrameworkCore;
using SMS.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SMS.Infrastructure.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
       public DbSet<Student> Students { get; set; }
    }
}
