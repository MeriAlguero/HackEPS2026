namespace TeachAI.Components.Data.Models
{
    public class StudentProgress
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public string Topic { get; set; } = string.Empty;

        public int Score { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;
    }
}
