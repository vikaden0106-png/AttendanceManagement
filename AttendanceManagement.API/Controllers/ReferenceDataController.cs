using AttendanceManagement.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagement.API.Controllers;

[ApiController]
[Route("api/reference")]
public class ReferenceDataController : ControllerBase
{
    private readonly AttendanceDbContext _db;
    public ReferenceDataController(AttendanceDbContext db) => _db = db;

    [HttpGet("groups")]
    public async Task<IActionResult> Groups(CancellationToken ct) =>
        Ok(await _db.StudyGroups.AsNoTracking().OrderBy(x => x.Name)
            .Select(x => new { x.Id, x.Name, x.Course, x.SpecialtyCode }).ToListAsync(ct));

    [HttpGet("students")]
    public async Task<IActionResult> Students([FromQuery] Guid? groupId, CancellationToken ct) =>
        Ok(await _db.Students.AsNoTracking()
            .Where(x => !groupId.HasValue || x.StudyGroupId == groupId.Value)
            .OrderBy(x => x.LastName)
            .Select(x => new { x.Id, x.LastName, x.FirstName, x.MiddleName,
                x.RecordBookNumber, x.StudyGroupId }).ToListAsync(ct));

    [HttpGet("teachers")]
    public async Task<IActionResult> Teachers(CancellationToken ct) =>
        Ok(await _db.Teachers.AsNoTracking().Select(x => new { x.Id, x.FullName, x.Department })
            .ToListAsync(ct));

    [HttpGet("subjects")]
    public async Task<IActionResult> Subjects(CancellationToken ct) =>
        Ok(await _db.Subjects.AsNoTracking().Select(x => new { x.Id, x.Name, x.Semester })
            .ToListAsync(ct));

    [HttpGet("statuses")]
    public async Task<IActionResult> Statuses(CancellationToken ct) =>
        Ok(await _db.AttendanceStatuses.AsNoTracking()
            .Select(x => new { x.Id, x.Name, x.IsExcused }).ToListAsync(ct));
}
