namespace HospitalityAI.Infrastructure.Llm;

using HospitalityAI.Domain.Interfaces;

public class BedrockLlmClient : ILlmClient
{
    public Task<string> CompleteAsync(string systemPrompt, string userPrompt, CancellationToken ct = default)
    {
        return Task.FromResult($"Bedrock response for: {systemPrompt.Substring(0, Math.Min(systemPrompt.Length, 40))}");
    }
}
