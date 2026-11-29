
namespace TeachAI.Components.Data.Models
{
    public class ActivityQuestion
    {
        public int Id { get; set; }

        public int LearningActivityId { get; set; }

        public LearningActivity? LearningActivity { get; set; }

        public string QuestionText { get; set; } = "";

        public string CodeSnippet { get; set; } = "";

        public string OptionA { get; set; } = "";

        public string OptionB { get; set; } = "";

        public string OptionC { get; set; } = "";

        public string CorrectOption { get; set; } = "";

        public string Hint1 { get; set; } = "";

        public string Hint2 { get; set; } = "";

        public string Explanation { get; set; } = "";
    }
}
