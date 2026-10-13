using AttendanceManagement.Domain.Entities;
using AttendanceManagement.Domain.Repositories;
using AttendanceManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagement.Infrastructure.Repositories;

public sealed class AttendanceRecordRepository : IAttendanceRecordRepository
{
    private readonly AttendanceDbContext _db;
    public AttendanceRecordRepository(AttendanceDbContext db) => _db = db;

    public Task<List<AttendanceRecord>> GetAllAsync(CancellationToken ct = default) =>
        _db.AttendanceRecords.AsNoTracking()
            .Include(x => x.Student).Include(x => x.AttendanceStatus)
            .OrderBy(x => x.MarkTime).ToListAsync(ct);

    public Task<AttendanceRecord?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.AttendanceRecords.AsNoTracking()
            .Include(x => x.Student).Include(x => x.AttendanceStatus)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<AttendanceRecord>> GetByLessonAsync(Guid lessonId, CancellationToken ct = default) =>
        _db.AttendanceRecords.AsNoTracking()
            .Include(x => x.Student).Include(x => x.AttendanceStatus)
            .Where(x => x.LessonId == lessonId)
            .OrderBy(x => x.Student!.LastName).ToListAsync(ct);

    // This query stays tracked so the existing API controller can modify it.
    public Task<AttendanceRecord?> GetAsync(Guid studentId, Guid lessonId, CancellationToken ct = default) =>
        _db.AttendanceRecords.SingleOrDefaultAsync(
            x => x.StudentId == studentId && x.LessonId == lessonId, ct);

    public async Task SaveAsync(AttendanceRecord item, CancellationToken ct = default)
    {
        var state = _db.Entry(item).State;
        if (state == EntityState.Detached)
        {
            var existing = await _db.AttendanceRecords
                .FirstOrDefaultAsync(x => x.Id == item.Id, ct);
            if (existing is null)
                _db.AttendanceRecords.Add(item);
            else
                _db.Entry(existing).CurrentValues.SetValues(item);
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var existing = await _db.AttendanceRecords.FindAsync(new object[] { id }, ct);
        if (existing is null) return false;
        _db.AttendanceRecords.Remove(existing);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public void ChangeTrackerClear() => _db.ChangeTracker.Clear();
}
