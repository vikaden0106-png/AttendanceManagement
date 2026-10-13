namespace AttendanceManagement.Domain.Entities;

public class AttendanceRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public Student? Student { get; set; }
    public Guid LessonId { get; set; }
    public Lesson? Lesson { get; set; }
    public Guid AttendanceStatusId { get; set; }
    public AttendanceStatus? AttendanceStatus { get; set; }
    public DateTime MarkTime { get; set; } = DateTime.UtcNow;
    public string Comment { get; set; } = "";
}
