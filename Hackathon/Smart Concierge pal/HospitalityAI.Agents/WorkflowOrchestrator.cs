namespace HospitalityAI.Agents;

using HospitalityAI.Agents.Operations;
using HospitalityAI.Domain.Enums;
using HospitalityAI.Domain.Interfaces;
using HospitalityAI.Domain.Models;

public class WorkflowOrchestrator
{
    private readonly ConciergeAgent _conciergeAgent;
    private readonly OperationsAgent _operationsAgent;
    private readonly IDataStore _dataStore;
    private readonly WorkflowIntentClassifier _intentClassifier = new();

    public WorkflowOrchestrator(ConciergeAgent conciergeAgent, OperationsAgent operationsAgent, IDataStore dataStore)
    {
        _conciergeAgent = conciergeAgent;
        _operationsAgent = operationsAgent;
        _dataStore = dataStore;
    }

    public async Task<string> RouteAsync(string message, CancellationToken ct = default)
    {
        var intent = _intentClassifier.Classify(message);

        if (intent == WorkflowIntent.Forecast)
        {
            var forecast = await _operationsAgent.GenerateForecastAsync(message, ct);
            return $"Forecast received: occupancy {forecast.PredictedOccupancyPercent:F0}% with {forecast.PredictedRoomServiceOrders} orders. {forecast.Notes}";
        }

        if (intent == WorkflowIntent.Operations)
        {
            var task = new StaffTask
            {
                Type = TaskType.Housekeeping,
                Description = message,
                Priority = TaskPriority.Medium,
                Status = TaskStatus.Pending,
                CreatedAt = DateTimeOffset.UtcNow,
                SlaMinutes = 20,
                PriorityReason = "Logged as an operations request from guest chat."
            };

            await _dataStore.SaveTaskAsync(task, ct);
            return "Your request has been logged with the operations team.";
        }

        return await _conciergeAgent.HandleChatAsync("guest", message, null, ct);
    }
}
