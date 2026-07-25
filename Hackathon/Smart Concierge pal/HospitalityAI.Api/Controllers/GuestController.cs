using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using HospitalityAI.Agents;
using HospitalityAI.Domain.Dtos;
using HospitalityAI.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalityAI.Api.Controllers;

[ApiController]
[Authorize(Roles = "Guest")]
[Route("api")]
public class GuestController : ControllerBase
{
    private readonly ConciergeAgent _conciergeAgent;
    private readonly WorkflowOrchestrator _orchestrator;
    private readonly IGuestService _guestService;
    private readonly IReservationService _reservationService;
    private readonly IHousekeepingService _housekeepingService;
    private readonly IMaintenanceService _maintenanceService;
    private readonly IOtpService _otpService;

    public GuestController(ConciergeAgent conciergeAgent, WorkflowOrchestrator orchestrator, IGuestService guestService, IReservationService reservationService, IHousekeepingService housekeepingService, IMaintenanceService maintenanceService, IOtpService otpService)
    {
        _conciergeAgent = conciergeAgent;
        _orchestrator = orchestrator;
        _guestService = guestService;
        _reservationService = reservationService;
        _housekeepingService = housekeepingService;
        _maintenanceService = maintenanceService;
        _otpService = otpService;
    }

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] GuestChatRequest request, CancellationToken ct)
    {
        var guestId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(guestId))
        {
            return Unauthorized(new { message = "Missing user identity." });
        }

        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { message = "Message is required." });
        }

        var reply = await _orchestrator.RouteAsync(request.Message, ct);
        return Ok(new { conversationId = request.ConversationId, replyOriginalLanguage = request.Language ?? "en", replyInGuestLanguage = reply, detectedLanguage = request.Language ?? "en" });
    }

    [HttpPost("orchestrator/message")]
    public async Task<IActionResult> OrchestratorMessage([FromBody] GuestChatRequest request, CancellationToken ct)
    {
        var guestId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(guestId))
        {
            return Unauthorized(new { message = "Missing user identity." });
        }

        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { message = "Message is required." });
        }

        var reply = await _orchestrator.RouteAsync(request.Message, ct);
        return Ok(new { conversationId = request.ConversationId, replyOriginalLanguage = request.Language ?? "en", replyInGuestLanguage = reply, detectedLanguage = request.Language ?? "en" });
    }

    [HttpPost("checkin/send-otp")]
    public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.ReservationCode))
        {
            return BadRequest(new { message = "Reservation code is required." });
        }

        var result = await _otpService.SendOtpAsync(request.ReservationCode, ct);
        return Ok(new { sent = result.Sent, maskedPhone = result.MaskedPhone, expiresInSeconds = 60, demoOtp = result.DemoOtp, message = result.Message });
    }

    [HttpPost("checkin/verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Otp))
        {
            return BadRequest(new { message = "OTP is required." });
        }

        var verified = await _otpService.VerifyOtpAsync(request.Otp, ct);
        return Ok(new { verified, message = verified ? "OTP verified." : "OTP verification failed." });
    }

    [HttpPost("checkin")]
    public async Task<IActionResult> CheckIn([FromBody] CheckInRequestDto request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.GuestId) || string.IsNullOrWhiteSpace(request.ReservationCode))
        {
            return BadRequest(new { message = "Guest ID and reservation code are required." });
        }

        var guestId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(guestId))
        {
            return Unauthorized(new { message = "Missing user identity." });
        }

        var result = await _guestService.CheckInAsync(guestId, request.ReservationCode, ct);
        return Ok(new { requestId = Guid.NewGuid().ToString(), status = "Verified", roomNumber = result.RoomNumber, digitalKeyIssued = true, verificationSummary = "ID/selfie verified successfully.", recommendations = Array.Empty<object>(), isCheckedIn = true });
    }

    [HttpPost("checkin/checkout")]
    public async Task<IActionResult> CheckOut(CancellationToken ct)
    {
        var guestId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(guestId))
        {
            return Unauthorized(new { message = "Missing user identity." });
        }

        var result = await _guestService.CheckOutAsync(guestId, ct);
        return Ok(new { requestId = Guid.NewGuid().ToString(), folioSummary = "Folio closed, key access revoked.", verificationSummary = "Checkout completed.", isCheckedIn = false });
    }

    [HttpGet("personalization/me")]
    public async Task<IActionResult> Personalization(CancellationToken ct)
    {
        var guestId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(guestId))
        {
            return Unauthorized(new { message = "Missing user identity." });
        }

        var guest = await _guestService.GetGuestAsync(guestId, ct);
        if (guest is null)
        {
            return NotFound(new { message = "Guest not found." });
        }

        var personalization = await _conciergeAgent.GetPersonalizationAsync(guestId, ct);
        return Ok(personalization);
    }

    [HttpPost("bookings")]
    public async Task<IActionResult> Book([FromBody] BookingRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Category) || string.IsNullOrWhiteSpace(request.SlotId) || string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { message = "Category, slot ID, and title are required." });
        }

        var guestId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(guestId))
        {
            return Unauthorized(new { message = "Missing user identity." });
        }

        var confirmation = await _guestService.BookRecommendationAsync(guestId, request.SlotId, ct);
        return Ok(new { success = confirmation.Success, message = confirmation.Message, confirmedTime = confirmation.ConfirmedTime });
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
    }

    public class GuestChatRequest
    {
        public string ConversationId { get; set; } = string.Empty;
        public string? GuestId { get; set; }
        [Required]
        public string Message { get; set; } = string.Empty;
        public string? Language { get; set; }
    }

    public class SendOtpRequest
    {
        [Required]
        public string ReservationCode { get; set; } = string.Empty;
    }

    public class VerifyOtpRequest
    {
        [Required]
        public string Otp { get; set; } = string.Empty;
    }

    public class BookingRequest
    {
        [Required]
        public string Category { get; set; } = string.Empty;
        [Required]
        public string SlotId { get; set; } = string.Empty;
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? SuggestedTime { get; set; }
    }
}
