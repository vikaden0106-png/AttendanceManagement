using AttendanceManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagement.Infrastructure.Data;

public static class DemoSeeder
{
    public static async Task SeedAsync(AttendanceDbContext db)
    {
        if (await db.StudyGroups.AnyAsync()) return;
        var group = new StudyGroup { Name = "ИСТ-331", Course = 3, SpecialtyCode = "09.03.02" };
        var teacher = new Teacher { FullName = "Петров Сергей Викторович",
            Position = "Доцент", Department = "Информационные системы" };
        var subject = new Subject { Name = "Проектирование информационных систем",
            Semester = 5, ControlForm = "Экзамен" };
        var student1 = new Student { LastName = "Иванов", FirstName = "Алексей",
            MiddleName = "Петрович", RecordBookNumber = "DEMO-001", StudyGroup = group };
        var student2 = new Student { LastName = "Смирнова", FirstName = "Анна",
            MiddleName = "Игоревна", RecordBookNumber = "DEMO-002", StudyGroup = group };
        var lesson = new Lesson { LessonDate = new DateTime(2026, 10, 13),
            LessonNumber = 2, LessonType = "Лабораторная работа",
            Topic = "Разработка модели предметной области",
            StudyGroup = group, Teacher = teacher, Subject = subject };
        var present = new AttendanceStatus { Name = "Присутствовал", IsExcused = false };
        var absent = new AttendanceStatus { Name = "Отсутствовал", IsExcused = false };
        var excused = new AttendanceStatus { Name = "Отсутствовал по уважительной причине", IsExcused = true };
        var late = new AttendanceStatus { Name = "Опоздал", IsExcused = false };
        db.AddRange(group, teacher, subject, student1, student2, lesson, present, absent, excused, late);
        await db.SaveChangesAsync();
        db.AttendanceRecords.AddRange(
            new AttendanceRecord { StudentId = student1.Id, LessonId = lesson.Id,
                AttendanceStatusId = present.Id },
            new AttendanceRecord { StudentId = student2.Id, LessonId = lesson.Id,
                AttendanceStatusId = late.Id, Comment = "Опоздание на 10 минут" });
        await db.SaveChangesAsync();
    }
}
