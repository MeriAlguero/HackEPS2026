
using Microsoft.EntityFrameworkCore;
using TeachAI.Components.Data.Models;

namespace TeachAI.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Código único para cada clase
            modelBuilder.Entity<Classroom>()
                .HasIndex(c => c.Code)
                .IsUnique();
            modelBuilder.Entity<Teacher>()
                .HasIndex(t => t.Email)
                .IsUnique();
            // Relación profesor-clases
            modelBuilder.Entity<Classroom>()
                .HasOne(c => c.Teacher)
                .WithMany(t => t.Classrooms)
                .HasForeignKey(c => c.TeacherId);

            // Relación clase-alumnos
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Classroom)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.ClassroomId);

            // Relación alumno-progreso
            modelBuilder.Entity<StudentProgress>()
                .HasOne(p => p.Student)
                .WithMany()
                .HasForeignKey(p => p.StudentId);
        }

        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentProgress> StudentProgresses { get; set; }
        public DbSet<Classroom> Classrooms { get; set; }
    }
}
