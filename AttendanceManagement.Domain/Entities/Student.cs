namespace AttendanceManagement.Domain.Entities;

public class Student
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string MiddleName { get; set; } = "";
    public string RecordBookNumber { get; set; } = "";
    public string Email { get; set; } = "";
    public Guid StudyGroupId { get; set; }
    public StudyGroup? StudyGroup { get; set; }
    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
}
