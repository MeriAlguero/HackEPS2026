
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
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.Email)
                .IsUnique();
            // Relación profesor-clases
            modelBuilder.Entity<Classroom>()
                .HasOne(c => c.Teacher)
                .WithMany(t => t.Classrooms)
                .HasForeignKey(c => c.TeacherId);

            // Relación muchos a muchos entre alumnos y aulas
            modelBuilder.Entity<StudentClassroom>()
                .HasKey(sc => new { sc.StudentId, sc.ClassroomId });

            modelBuilder.Entity<StudentClassroom>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.Classrooms)
                .HasForeignKey(sc => sc.StudentId);

            modelBuilder.Entity<StudentClassroom>()
                .HasOne(sc => sc.Classroom)
                .WithMany(c => c.StudentClassrooms)
                .HasForeignKey(sc => sc.ClassroomId);

            // Relación alumno-progreso
            modelBuilder.Entity<StudentProgress>()
                .HasOne(p => p.Student)
                .WithMany()
                .HasForeignKey(p => p.StudentId);
            modelBuilder.Entity<LearningActivity>()
                .HasOne(a => a.Classroom)
                .WithMany()
                .HasForeignKey(a => a.ClassroomId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ActivityQuestion>()
                .HasOne(q => q.LearningActivity)
                .WithMany(a => a.Questions)
                .HasForeignKey(q => q.LearningActivityId);

            modelBuilder.Entity<ChatMessage>()
                .HasOne(m => m.Student)
                .WithMany()
                .HasForeignKey(m => m.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<StudentProgress> StudentProgresses { get; set; }
        public DbSet<Classroom> Classrooms { get; set; }
        public DbSet<StudentClassroom> StudentClassrooms { get; set; }
        public DbSet<ExerciseAttempt> ExerciseAttempts { get; set; }
        public DbSet<LearningActivity> LearningActivities { get; set; }
        public DbSet<ActivityQuestion> ActivityQuestions { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
    }
}
