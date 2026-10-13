using AttendanceManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AttendanceManagement.Infrastructure.Data;

public class AttendanceDbContext : DbContext
{
    public AttendanceDbContext(DbContextOptions<AttendanceDbContext> options) : base(options) { }

    public DbSet<StudyGroup> StudyGroups => Set<StudyGroup>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<AttendanceStatus> AttendanceStatuses => Set<AttendanceStatus>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<StudyGroup>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Student>().HasIndex(x => x.RecordBookNumber).IsUnique();
        modelBuilder.Entity<Student>()
            .HasOne(x => x.StudyGroup).WithMany(x => x.Students)
            .HasForeignKey(x => x.StudyGroupId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Lesson>()
            .HasOne(x => x.StudyGroup).WithMany(x => x.Lessons)
            .HasForeignKey(x => x.StudyGroupId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Lesson>()
            .HasOne(x => x.Teacher).WithMany(x => x.Lessons)
            .HasForeignKey(x => x.TeacherId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Lesson>()
            .HasOne(x => x.Subject).WithMany(x => x.Lessons)
            .HasForeignKey(x => x.SubjectId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AttendanceRecord>()
            .HasOne(x => x.Student).WithMany(x => x.AttendanceRecords)
            .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AttendanceRecord>()
            .HasOne(x => x.Lesson).WithMany(x => x.AttendanceRecords)
            .HasForeignKey(x => x.LessonId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AttendanceRecord>()
            .HasOne(x => x.AttendanceStatus).WithMany(x => x.AttendanceRecords)
            .HasForeignKey(x => x.AttendanceStatusId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AttendanceRecord>()
            .HasIndex(x => new { x.StudentId, x.LessonId }).IsUnique();
        modelBuilder.Entity<AttendanceStatus>().HasIndex(x => x.Name).IsUnique();
    }
}
