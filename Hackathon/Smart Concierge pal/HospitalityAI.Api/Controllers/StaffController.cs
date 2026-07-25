using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using HospitalityAI.Agents;
using HospitalityAI.Domain.Dtos;
using HospitalityAI.Domain.Enums;
using HospitalityAI.Domain.Interfaces;
using HospitalityAI.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalityAI.Api.Controllers;

[ApiController]
[Authorize(Roles = "Staff")]
[Route("api/dashboard")]
public class StaffController : ControllerBase
{
    private readonly IDataStore _dataStore;
    private readonly OperationsAgent _operationsAgent;
    private readonly IForecastService _forecastService;

    public StaffController(IDataStore dataStore, OperationsAgent operationsAgent, IForecastService forecastService)
    {
        _dataStore = dataStore;
        _operationsAgent = operationsAgent;
        _forecastService = forecastService;
    }

    [HttpGet("tasks")]
    public async Task<IActionResult> GetTasks(CancellationToken ct)
    {
        var tasks = await _dataStore.GetTasksAsync(null, null, 1, 100, ct);
        return Ok(tasks.Select(MapTask).ToList());
    }

    [HttpPost("tasks")]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Description))
        {
            return BadRequest(new { message = "Description is required." });
        }

        var task = new StaffTask
        {
            Type = Enum.TryParse<TaskType>(request.Type, true, out var parsedType) ? parsedType : TaskType.Housekeeping,
            RoomNumber = request.RoomNumber ?? string.Empty,
            Description = request.Description,
            Status = HospitalityAI.Domain.Enums.TaskStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow,
            SlaMinutes = request.SlaMinutes <= 0 ? 20 : request.SlaMinutes,
            Priority = TaskPriority.Medium,
            PriorityReason = "Created from the staff dashboard."
        };

        var saved = await _dataStore.SaveTaskAsync(task, ct);
        return CreatedAtAction(nameof(GetTasks), new { taskId = saved.Id }, MapTask(saved));
    }

    [HttpPost("tasks/{taskId}/complete")]
    public async Task<IActionResult> CompleteTask(string taskId, CancellationToken ct)
    {
        var task = await _dataStore.GetTaskByIdAsync(taskId, ct);
        if (task is null)
        {
            return NotFound(new { message = "Task not found." });
        }

        task.Status = HospitalityAI.Domain.Enums.TaskStatus.Completed;
        var saved = await _dataStore.SaveTaskAsync(task, ct);
        return Ok(MapTask(saved));
    }

    [HttpGet("forecast")]
    public async Task<IActionResult> Forecast(CancellationToken ct)
    {
        var forecast = await _operationsAgent.GenerateForecastAsync("staff dashboard", ct);
        return Ok(new
        {
            forDate = forecast.ForDate,
            predictedOccupancyPercent = forecast.PredictedOccupancyPercent,
            predictedRoomServiceOrders = forecast.PredictedRoomServiceOrders,
            recommendedHousekeepingStaff = forecast.RecommendedHousekeepingStaff,
            recommendedFrontDeskStaff = forecast.RecommendedFrontDeskStaff,
            inventoryRecommendations = forecast.RecommendedInventory,
            recentHistory = Array.Empty<object>(),
            reasoningSteps = Array.Empty<object>(),
            notes = forecast.Notes
        });
    }

    [HttpGet("guests")]
    public async Task<IActionResult> Guests(CancellationToken ct)
    {
        var guests = await _dataStore.GetGuestsAsync(1, 100, ct);
        return Ok(guests.Select(guest => new
        {
            id = guest.Id,
            fullName = guest.FullName,
            preferredLanguage = guest.PreferredLanguage,
            loyaltyTier = guest.LoyaltyTier,
            roomNumber = guest.RoomNumber,
            reservationCode = guest.ReservationCode
        }));
    }

    [HttpGet("tickets")]
    public async Task<IActionResult> Tickets(CancellationToken ct)
    {
        var tickets = await _dataStore.GetTicketsAsync(null, 1, 100, ct);
        return Ok(tickets.Items.Select(ticket => new TicketDto
        {
            Id = ticket.Id,
            GuestId = ticket.GuestId,
            GuestName = ticket.GuestName,
            RoomNumber = ticket.RoomNumber,
            Message = ticket.Message,
            Status = ticket.Status
        }));
    }

    [HttpPost("tickets/{ticketId}/resolve")]
    public async Task<IActionResult> ResolveTicket(string ticketId, CancellationToken ct)
    {
        var ticket = await _dataStore.GetTicketByIdAsync(ticketId, ct);
        if (ticket is null)
        {
            return NotFound(new { message = "Ticket not found." });
        }

        ticket.Status = "Resolved";
        var saved = await _dataStore.SaveTicketAsync(ticket, ct);
        return Ok(new TicketDto
        {
            Id = saved.Id,
            GuestId = saved.GuestId,
            GuestName = saved.GuestName,
            RoomNumber = saved.RoomNumber,
            Message = saved.Message,
            Status = saved.Status
        });
    }

    private static TaskDto MapTask(StaffTask task)
    {
        return new TaskDto
        {
            Id = task.Id,
            Type = task.Type,
            RoomNumber = task.RoomNumber,
            Description = task.Description,
            Priority = task.Priority,
            Status = task.Status,
            CreatedAt = task.CreatedAt,
            SlaMinutes = task.SlaMinutes,
            AssignedTo = task.AssignedTo,
            PriorityReason = task.PriorityReason
        };
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
    }

    public class CreateTaskRequest
    {
        [Required]
        public string Type { get; set; } = string.Empty;
        public string? RoomNumber { get; set; }
        [Required]
        public string Description { get; set; } = string.Empty;
        public int SlaMinutes { get; set; }
    }
}
