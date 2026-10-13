namespace AttendanceManagement.Domain.Entities;

public class Lesson
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime LessonDate { get; set; }
    public int LessonNumber { get; set; }
    public string LessonType { get; set; } = "";
    public string Topic { get; set; } = "";
    public Guid StudyGroupId { get; set; }
    public StudyGroup? StudyGroup { get; set; }
    public Guid TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
    public Guid SubjectId { get; set; }
    public Subject? Subject { get; set; }
    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
}
