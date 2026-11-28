namespace TeachAI.Components.Data.Models
{
    public class StudentClassroom
    {
        public int StudentId { get; set; }

        public Student Student { get; set; } = null!;

        public int ClassroomId { get; set; }

        public Classroom Classroom { get; set; } = null!;

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    }
}