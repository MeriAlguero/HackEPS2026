namespace TeachAI.Components.Data.Models
{
    public class Student
    {
        // Unique identifier
        public int Id { get; set; }

        // Personal information
        public string FirstName { get; set; } = "";

        public string LastName { get; set; } = "";

        public string Email { get; set; } = "";

        // Student information
        public DateTime EnrollmentDate { get; set; }
            = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
        public int ClassroomId { get; set; }

        public Classroom? Classroom { get; set; }
    }
}
