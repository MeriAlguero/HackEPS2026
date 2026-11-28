
using Microsoft.EntityFrameworkCore;
using TeachAI.Components.Data.Models;

namespace TeachAI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentProgress> StudentProgresses { get; set; }
    }
}
