namespace TeachAI.Components.Data.Models
{
    public class Classroom
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public int TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public ICollection<StudentClassroom> StudentClassrooms { get; set; }
    = new List<StudentClassroom>();
    }

}
