using AttendanceManagement.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagement.API.Controllers;

[ApiController]
[Route("api/lessons")]
public class LessonsController : ControllerBase
{
    private readonly AttendanceDbContext _db;
    public LessonsController(AttendanceDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] Guid? groupId,
        [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        if (from.HasValue && to.HasValue && from > to)
            return BadRequest("Начало периода не может быть позже его окончания.");
        var query = _db.Lessons.AsNoTracking().AsQueryable();
        if (groupId.HasValue) query = query.Where(x => x.StudyGroupId == groupId.Value);
        if (from.HasValue) query = query.Where(x => x.LessonDate >= from.Value.Date);
        if (to.HasValue) query = query.Where(x => x.LessonDate < to.Value.Date.AddDays(1));
        return Ok(await query.OrderBy(x => x.LessonDate).ThenBy(x => x.LessonNumber)
            .Select(x => new {
                x.Id, x.LessonDate, x.LessonNumber, x.LessonType, x.Topic, x.StudyGroupId,
                Subject = x.Subject!.Name, Teacher = x.Teacher!.FullName
            }).ToListAsync(ct));
    }
}
