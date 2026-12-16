using AttendanceManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagement.Infrastructure.Data;

public static class DemoSeeder
{
    public static async Task SeedAsync(AttendanceDbContext db)
    {
        if (!await db.StudyGroups.AnyAsync()) await SeedInitialDemoAsync(db);
        await SeedScheduleAsync(db);
    }

    private static async Task SeedInitialDemoAsync(AttendanceDbContext db)
    {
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

    private static async Task SeedScheduleAsync(AttendanceDbContext db)
    {
        const string safety = "Безопасность жизнедеятельности";
        const string multimedia = "Мультимедиа-технологии в проектировании и дизайне";
        const string interfaces = "Проектирование интерфейсов информационных систем";
        const string domainDesign = "Предметно-ориентированное проектирование автоматизированных систем управления";
        const string visual = "Проектирование средств визуальной коммуникации";
        const string industrial = "Промышленный дизайн";
        const string advertising = "Компьютерные технологии в рекламе и дизайне";
        const string tools = "Инструментальные средства информационных систем";
        const string practice = "Практическое занятие";
        const string lecture = "Лекция";
        const string lab = "Лабораторная работа";
        const string akimov = "Акимов Сергей Викторович";
        const string maltseva = "Мальцева Ольга Львовна";
        const string voloshinov = "Волошинов Денис Вячеславович";
        const string boyashova = "Бояшова Елена Петровна";
        const string musaeva = "Мусаева Татьяна Вагиф кызы";
        const string davydova = "Давыдова Екатерина Викторовна";
        const string dolgaya = "Долгая Нина Александровна";

        var schedule = new (string Group, int Month, int Day, int Number,
            string Subject, string Teacher, string Type)[]
        {
            ("ИСТ-331", 11, 30, 2, safety, maltseva, practice),
            ("ИСТ-331", 11, 30, 3, multimedia, voloshinov, lab),
            ("ИСТ-331", 11, 30, 4, interfaces, boyashova, practice),
            ("ИСТ-331", 11, 30, 5, domainDesign, akimov, lecture),
            ("ИСТ-331", 12, 1, 1, multimedia, voloshinov, practice),
            ("ИСТ-331", 12, 1, 2, visual, voloshinov, lecture),
            ("ИСТ-331", 12, 1, 3, industrial, musaeva, practice),
            ("ИСТ-331", 12, 3, 1, safety, maltseva, lecture),
            ("ИСТ-331", 12, 3, 2, industrial, boyashova, lecture),
            ("ИСТ-331", 12, 3, 3, industrial, musaeva, practice),
            ("ИСТ-331", 12, 3, 4, advertising, "Гунина Елена Викторовна", practice),
            ("ИСТ-331", 12, 4, 1, domainDesign, "Шабанов Александр Павлович", practice),
            ("ИСТ-331", 12, 4, 2, tools, davydova, practice),
            ("ИСТ-331", 12, 4, 3, safety, maltseva, practice),
            ("ИСТ-331", 12, 4, 4, tools, davydova, practice),
            ("ИСТ-331", 12, 5, 2, interfaces, dolgaya, lab),
            ("ИСТ-331", 12, 5, 3, interfaces, dolgaya, lab),
            ("ИСТ-361", 12, 3, 2, "Генетические алгоритмы и нейроэволюция", akimov, practice),
            ("РА-2511", 12, 3, 3, "Принципы построения объектно-ориентированного программного обеспечения автоматизированных систем", akimov, practice),
            ("ИСТ-341", 12, 3, 4, "Автоматизация управления жизненным циклом изделия", akimov, lab),
            ("МАП-2611", 12, 3, 6, "Интеллектуальные технологии в CALS", akimov, lab),
            ("МАП-2611", 12, 3, 7, "Многоаспектное геоинформационное моделирование", akimov, practice)
        };

        var groups = await db.StudyGroups.ToDictionaryAsync(x => x.Name);
        var subjects = (await db.Subjects.ToListAsync()).ToLookup(x => x.Name)
            .ToDictionary(x => x.Key, x => x.First());
        var teachers = (await db.Teachers.ToListAsync()).ToLookup(x => x.FullName)
            .ToDictionary(x => x.Key, x => x.First());
        var lessonKeys = (await db.Lessons
            .Select(x => new { x.StudyGroupId, x.LessonDate, x.LessonNumber }).ToListAsync())
            .Select(x => (x.StudyGroupId, x.LessonDate, x.LessonNumber)).ToHashSet();

        foreach (var item in schedule)
        {
            if (!groups.TryGetValue(item.Group, out var group))
            {
                group = new StudyGroup { Name = item.Group, Course = 1 };
                groups.Add(item.Group, group);
                db.StudyGroups.Add(group);
            }
            if (!subjects.TryGetValue(item.Subject, out var subject))
            {
                subject = new Subject { Name = item.Subject, Semester = 1 };
                subjects.Add(item.Subject, subject);
                db.Subjects.Add(subject);
            }
            if (!teachers.TryGetValue(item.Teacher, out var teacher))
            {
                teacher = new Teacher { FullName = item.Teacher };
                teachers.Add(item.Teacher, teacher);
                db.Teachers.Add(teacher);
            }

            var date = new DateTime(2026, item.Month, item.Day);
            if (lessonKeys.Add((group.Id, date, item.Number)))
            {
                db.Lessons.Add(new Lesson
                {
                    StudyGroup = group, Subject = subject, Teacher = teacher,
                    LessonDate = date, LessonNumber = item.Number, LessonType = item.Type
                });
            }
        }

        string[] surnames = ["Андреев", "Белов", "Васильев", "Громов", "Денисов", "Егоров",
            "Жуков", "Зайцев", "Ильин", "Козлов", "Лебедев", "Морозов", "Никитин",
            "Орлов", "Павлов", "Романов"];
        string[] names = ["Артём", "Илья", "Матвей", "Михаил", "Даниил", "Лев", "Роман", "Никита"];
        foreach (var groupName in schedule.Select(x => x.Group).Distinct())
        {
            var group = groups[groupName];
            var count = await db.Students.CountAsync(x => x.StudyGroupId == group.Id);
            var numbers = (await db.Students.Where(x => x.RecordBookNumber.StartsWith($"DEMO-{groupName}-"))
                .Select(x => x.RecordBookNumber).ToListAsync()).ToHashSet();
            for (var index = 0; index < surnames.Length && count < 16; index++)
            {
                var number = $"DEMO-{groupName}-{index + 1:D2}";
                if (!numbers.Add(number)) continue;
                db.Students.Add(new Student
                {
                    StudyGroup = group, RecordBookNumber = number,
                    FirstName = names[index % names.Length], LastName = surnames[index]
                });
                count++;
            }
        }

        await db.SaveChangesAsync();
    }
}
