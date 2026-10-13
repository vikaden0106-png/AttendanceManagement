using System.ComponentModel.DataAnnotations;

namespace AttendanceManagement.API.Models;

public sealed class AttendanceMarkRequest
{
    [Required] public Guid StudentId { get; set; }
    [Required] public Guid AttendanceStatusId { get; set; }
    [MaxLength(500)] public string Comment { get; set; } = "";
}
