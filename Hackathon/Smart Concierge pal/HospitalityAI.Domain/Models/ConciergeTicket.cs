namespace HospitalityAI.Domain.Models;

using System.ComponentModel.DataAnnotations;

public class ConciergeTicket
{
    [Required]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string? GuestId { get; set; }

    [Required]
    [MaxLength(128)]
    public string GuestName { get; set; } = string.Empty;

    [MaxLength(32)]
    public string RoomNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(2048)]
    public string Message { get; set; } = string.Empty;

    [Required]
    [MaxLength(16)]
    public string Status { get; set; } = "Open";

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
