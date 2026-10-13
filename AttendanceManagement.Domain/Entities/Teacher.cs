namespace AttendanceManagement.Domain.Entities;

public class Teacher
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = "";
    public string Position { get; set; } = "";
    public string Department { get; set; } = "";
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
