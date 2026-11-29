
namespace TeachAI.Components.Data.Models
{
    public class LearningActivity
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public int ClassroomId { get; set; }

        public Classroom? Classroom { get; set; }

        public bool IsPublished { get; set; } = false;

        public bool IsPredefined { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ActivityQuestion> Questions { get; set; }
            = new List<ActivityQuestion>();
    }
}
