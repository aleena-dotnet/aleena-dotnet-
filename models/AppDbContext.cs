using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.models;

namespace StudentManagementSystem.models
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

    }
}
