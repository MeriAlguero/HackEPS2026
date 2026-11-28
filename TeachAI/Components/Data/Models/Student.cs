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
        public string PasswordHash { get; set; } = "";
        // Student information
        public DateTime EnrollmentDate { get; set; }
            = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
        public ICollection<StudentClassroom> Classrooms { get; set; }
    = new List<StudentClassroom>();
    }
}
