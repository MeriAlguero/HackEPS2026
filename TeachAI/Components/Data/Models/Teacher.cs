namespace TeachAI.Components.Data.Models
{
    public class Teacher
    {
        public int Id { get; set; }

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string PasswordHash { get; set; } = "";
        public ICollection<Classroom> Classrooms { get; set; } = new List<Classroom>();
    }
}
