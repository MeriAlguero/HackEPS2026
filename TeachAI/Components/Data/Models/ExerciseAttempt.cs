
namespace TeachAI.Components.Data.Models
{
    public class ExerciseAttempt
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public Student? Student { get; set; }

        public string Topic { get; set; } = string.Empty;

        public string ExerciseTitle { get; set; } = string.Empty;

        public string Answer { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }

        public bool UsedHint { get; set; }

        public DateTime AttemptDate { get; set; } = DateTime.UtcNow;
    }
}
