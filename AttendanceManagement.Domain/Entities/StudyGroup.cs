namespace AttendanceManagement.Domain.Entities;

public class StudyGroup
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public int Course { get; set; }
    public string SpecialtyCode { get; set; } = "";
    public ICollection<Student> Students { get; set; } = new List<Student>();
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
