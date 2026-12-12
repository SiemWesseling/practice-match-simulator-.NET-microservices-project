namespace MatchApi;

public enum MatchStatus {Pending, Completed}

public class Match
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public required string HomeTeam { get; set; };
    public required string AwayTeam { get; set; };
    public MatchStatus Status { get; set; } = MatchStatus.Pending;
    public int? HomeGoals { get; set; };
    public int? AwayGoals { get; set; };
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}