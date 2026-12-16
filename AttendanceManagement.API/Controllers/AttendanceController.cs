using AttendanceManagement.API.Models;
using AttendanceManagement.Domain.Entities;
using AttendanceManagement.Domain.Repositories;
using AttendanceManagement.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagement.API.Controllers;

[ApiController]
[Route("api/attendance")]
public class AttendanceController : ControllerBase
{
    private readonly AttendanceDbContext _db;
    private readonly IAttendanceRecordRepository _records;
    public AttendanceController(AttendanceDbContext db, IAttendanceRecordRepository records)
    {
        _db = db;
        _records = records;
    }

    [HttpGet("lesson/{lessonId:guid}")]
    public async Task<IActionResult> Journal(Guid lessonId, CancellationToken ct)
    {
        if (!await _db.Lessons.AnyAsync(x => x.Id == lessonId, ct)) return NotFound("Занятие не найдено.");
        var records = await _records.GetByLessonAsync(lessonId, ct);
        return Ok(records.Select(x => new {
            x.Id, x.StudentId, x.AttendanceStatusId,
            Student = $"{x.Student!.LastName} {x.Student.FirstName} {x.Student.MiddleName}".Trim(),
            Status = x.AttendanceStatus!.Name, x.Comment, x.MarkTime
        }));
    }

    [HttpPut("lesson/{lessonId:guid}")]
    public async Task<IActionResult> Mark(Guid lessonId, [FromBody] AttendanceMarkRequest request,
        CancellationToken ct) => await SaveMark(lessonId, request, false, ct);

    [HttpPost("lesson/{lessonId:guid}")]
    public async Task<IActionResult> Create(Guid lessonId, AttendanceMarkRequest request, CancellationToken ct) =>
        await SaveMark(lessonId, request, true, ct);

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetRecord(Guid id, CancellationToken ct)
    {
        var record = await _records.GetByIdAsync(id, ct);
        if (record is null) return NotFound();
        return Ok(new { record.Id, record.StudentId, record.LessonId,
            record.AttendanceStatusId, record.Comment, record.MarkTime });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        await _records.DeleteAsync(id, ct) ? NoContent() : NotFound();

    private async Task<IActionResult> SaveMark(Guid lessonId, AttendanceMarkRequest request,
        bool createOnly, CancellationToken ct)
    {
        var lesson = await _db.Lessons.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == lessonId, ct);
        if (lesson is null) return NotFound("Занятие не найдено.");
        if (!await _db.Students.AnyAsync(x => x.Id == request.StudentId &&
                x.StudyGroupId == lesson.StudyGroupId, ct))
            return BadRequest("Обучающийся не принадлежит группе данного занятия.");
        if (!await _db.AttendanceStatuses.AnyAsync(x => x.Id == request.AttendanceStatusId, ct))
            return BadRequest("Статус посещения не найден.");

        var record = await _records.GetAsync(request.StudentId, lessonId, ct);
        if (createOnly && record is not null) return Conflict("Отметка уже существует.");
        if (record is null)
        {
            record = new AttendanceRecord { StudentId = request.StudentId, LessonId = lessonId };
        }
        record.AttendanceStatusId = request.AttendanceStatusId;
        record.Comment = request.Comment ?? string.Empty;
        record.MarkTime = DateTime.UtcNow;
        await _records.SaveAsync(record, ct);
        var result = new { record.Id, record.StudentId, record.LessonId,
            record.AttendanceStatusId, record.Comment, record.MarkTime };
        return createOnly ? CreatedAtAction(nameof(GetRecord), new { id = record.Id }, result) : Ok(result);
    }

    [HttpGet("student/{studentId:guid}")]
    public async Task<IActionResult> StudentHistory(Guid studentId, CancellationToken ct)
    {
        if (!await _db.Students.AnyAsync(x => x.Id == studentId, ct)) return NotFound("Обучающийся не найден.");
        return Ok(await _db.AttendanceRecords.AsNoTracking()
            .Where(x => x.StudentId == studentId).OrderBy(x => x.Lesson!.LessonDate)
            .Select(x => new { x.LessonId, x.Lesson!.LessonDate,
                Subject = x.Lesson.Subject!.Name,
                Status = x.AttendanceStatus!.Name, x.Comment })
            .ToListAsync(ct));
    }

    [HttpGet("report")]
    public async Task<IActionResult> Report([FromQuery] Guid groupId,
        [FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
    {
        if (from.Date > to.Date) return BadRequest("Некорректный период.");
        if (!await _db.StudyGroups.AnyAsync(x => x.Id == groupId, ct))
            return NotFound("Учебная группа не найдена.");
        var rows = await _db.AttendanceRecords.AsNoTracking()
            .Where(x => x.Lesson!.StudyGroupId == groupId
                && x.Lesson.LessonDate >= from.Date
                && x.Lesson.LessonDate < to.Date.AddDays(1))
            .GroupBy(x => new { x.StudentId, x.Student!.LastName, x.Student.FirstName,
                x.AttendanceStatus!.Name })
            .Select(g => new { g.Key.StudentId, g.Key.LastName, g.Key.FirstName,
                Status = g.Key.Name, Count = g.Count() })
            .OrderBy(x => x.LastName).ThenBy(x => x.FirstName).ToListAsync(ct);
        return Ok(new { groupId, from = from.Date, to = to.Date, records = rows });
    }
}
