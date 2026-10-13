namespace AttendanceManagement.Domain.Entities;

public class Subject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public int Semester { get; set; }
    public string ControlForm { get; set; } = "";
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
