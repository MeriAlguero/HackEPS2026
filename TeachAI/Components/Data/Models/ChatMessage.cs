
namespace TeachAI.Components.Data.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public string Message { get; set; } = "";

        // true = student, false = TechAI
        public bool IsFromStudent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
