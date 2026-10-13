using AttendanceManagement.Domain.Repositories;
using AttendanceManagement.Infrastructure.Data;
using AttendanceManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AttendanceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Database")));
builder.Services.AddScoped<IAttendanceRecordRepository, AttendanceRecordRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.MapControllers();

// Демонстрационные данные загружаются только при явном включении в настройках.
if (app.Configuration.GetValue<bool>("SeedDemoData"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AttendanceDbContext>();
    await db.Database.MigrateAsync();
    await DemoSeeder.SeedAsync(db);
}
app.Run();
