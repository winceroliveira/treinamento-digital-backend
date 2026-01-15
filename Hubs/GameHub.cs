using Microsoft.AspNetCore.SignalR;

namespace CorporateRPG.Hubs;

/// <summary>
/// SignalR Hub for real-time game synchronization
/// Handles timer sync, state updates, and team decision broadcasting
/// </summary>
public class GameHub : Hub
{
    /// <summary>
    /// Called when a player joins a game session
    /// </summary>
    public async Task JoinGameSession(string sessionId, string userId, string role)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"session-{sessionId}");
        
        // Notify all players in the session
        await Clients.Group($"session-{sessionId}")
            .SendAsync("PlayerJoined", new
            {
                UserId = userId,
                Role = role,
                Timestamp = DateTime.UtcNow
            });
    }

    /// <summary>
    /// Broadcast decision submission to all players in session
    /// </summary>
    public async Task SubmitDecision(string sessionId, string role, string decision)
    {
        await Clients.Group($"session-{sessionId}")
            .SendAsync("DecisionSubmitted", new
            {
                Role = role,
                Decision = decision,
                Timestamp = DateTime.UtcNow
            });
    }

    /// <summary>
    /// Sync timer state across all clients
    /// </summary>
    public async Task SyncTimer(string sessionId, int remainingSeconds)
    {
        await Clients.Group($"session-{sessionId}")
            .SendAsync("TimerUpdate", new
            {
                RemainingSeconds = remainingSeconds,
                Timestamp = DateTime.UtcNow
            });
    }

    /// <summary>
    /// Broadcast scenario transition
    /// </summary>
    public async Task TransitionScenario(string sessionId, int scenarioId)
    {
        await Clients.Group($"session-{sessionId}")
            .SendAsync("ScenarioTransition", new
            {
                ScenarioId = scenarioId,
                Timestamp = DateTime.UtcNow
            });
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        // Handle cleanup when a player disconnects
        await base.OnDisconnectedAsync(exception);
    }
}
