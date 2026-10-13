using AttendanceManagement.Domain.Entities;
using AttendanceManagement.Infrastructure.Data;
using AttendanceManagement.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AttendanceManagement.Tests;

public sealed class AttendanceRepositoryTests
{
    private static async Task<TestDatabase> CreateDatabaseAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AttendanceDbContext>()
            .UseSqlite(connection).Options;
        var db = new AttendanceDbContext(options);
        await db.Database.EnsureCreatedAsync();

        var group = new StudyGroup { Name = "ТЕСТ-101", Course = 1 };
        var student = new Student { LastName = "Тестов", FirstName = "Иван",
            RecordBookNumber = "TEST-001", StudyGroup = group };
        var teacher = new Teacher { FullName = "Тестовый преподаватель" };
        var subject = new Subject { Name = "Тестовая дисциплина", Semester = 1 };
        var lesson = new Lesson { LessonDate = new DateTime(2026, 10, 13),
            LessonNumber = 1, StudyGroup = group, Subject = subject, Teacher = teacher };
        var present = new AttendanceStatus { Name = "Присутствовал" };
        var absent = new AttendanceStatus { Name = "Отсутствовал" };
        db.AddRange(group, student, teacher, subject, lesson, present, absent);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        return new TestDatabase(connection, db, student.Id, lesson.Id, present.Id, absent.Id);
    }

    [Fact]
    public async Task Add_And_GetById_Returns_Saved_Record()
    {
        await using var data = await CreateDatabaseAsync();
        var repository = new AttendanceRecordRepository(data.Context);
        var item = data.NewRecord();
        await repository.SaveAsync(item);
        repository.ChangeTrackerClear();
        var result = await repository.GetByIdAsync(item.Id);
        Assert.NotNull(result);
        Assert.Equal(data.StudentId, result.StudentId);
        Assert.Single(await repository.GetAllAsync());
    }

    [Fact]
    public async Task Update_Changes_Status_And_Comment()
    {
        await using var data = await CreateDatabaseAsync();
        var repository = new AttendanceRecordRepository(data.Context);
        var item = data.NewRecord();
        await repository.SaveAsync(item);
        repository.ChangeTrackerClear();
        var stored = await repository.GetAsync(data.StudentId, data.LessonId);
        Assert.NotNull(stored);
        stored.AttendanceStatusId = data.AbsentId;
        stored.Comment = "Причина уточняется";
        await repository.SaveAsync(stored);
        repository.ChangeTrackerClear();
        var result = await repository.GetByIdAsync(item.Id);
        Assert.NotNull(result);
        Assert.Equal(data.AbsentId, result.AttendanceStatusId);
        Assert.Equal("Причина уточняется", result.Comment);
    }

    [Fact]
    public async Task Delete_Removes_Record()
    {
        await using var data = await CreateDatabaseAsync();
        var repository = new AttendanceRecordRepository(data.Context);
        var item = data.NewRecord();
        await repository.SaveAsync(item);
        Assert.True(await repository.DeleteAsync(item.Id));
        Assert.Null(await repository.GetByIdAsync(item.Id));
        Assert.Empty(await repository.GetAllAsync());
        Assert.False(await repository.DeleteAsync(item.Id));
    }

    [Fact]
    public async Task GetByLesson_Returns_Only_Matching_Lesson()
    {
        await using var data = await CreateDatabaseAsync();
        var repository = new AttendanceRecordRepository(data.Context);
        await repository.SaveAsync(data.NewRecord());
        Assert.Single(await repository.GetByLessonAsync(data.LessonId));
        Assert.Empty(await repository.GetByLessonAsync(Guid.NewGuid()));
    }

    private sealed class TestDatabase : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;
        public AttendanceDbContext Context { get; }
        public Guid StudentId { get; }
        public Guid LessonId { get; }
        public Guid PresentId { get; }
        public Guid AbsentId { get; }

        public TestDatabase(SqliteConnection connection, AttendanceDbContext context,
            Guid studentId, Guid lessonId, Guid presentId, Guid absentId)
        {
            _connection = connection;
            Context = context;
            StudentId = studentId;
            LessonId = lessonId;
            PresentId = presentId;
            AbsentId = absentId;
        }

        public AttendanceRecord NewRecord() => new()
        {
            StudentId = StudentId, LessonId = LessonId,
            AttendanceStatusId = PresentId,
            Comment = "Отмечен в журнале"
        };

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
