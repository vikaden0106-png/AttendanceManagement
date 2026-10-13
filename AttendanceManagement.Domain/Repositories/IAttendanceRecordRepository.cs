using AttendanceManagement.Domain.Entities;

namespace AttendanceManagement.Domain.Repositories;

public interface IAttendanceRecordRepository
{
    Task<List<AttendanceRecord>> GetAllAsync(CancellationToken ct = default);
    Task<AttendanceRecord?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<AttendanceRecord>> GetByLessonAsync(Guid lessonId, CancellationToken ct = default);
    Task<AttendanceRecord?> GetAsync(Guid studentId, Guid lessonId, CancellationToken ct = default);
    Task SaveAsync(AttendanceRecord item, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
    void ChangeTrackerClear();
}
