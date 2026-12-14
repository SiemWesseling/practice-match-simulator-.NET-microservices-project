namespace MatchApi;

public record CreateMatchRequest(string? HomeTeam, string? AwayTeam);

public record MatchResponse(
    Guid id,
    string HomeTeam,
    string AwayTeam,
    string Status,
    int? HomeGoals,
    int? AwayGoals,
    DateTime CreatedAt,
    DateTime? CompletedAt
);

public static class MatchMappings
{
    public static MatchResponse ToResponse(this Match m) => new(m.Id, m.HomeTeam, m.AwayTeam, m.Status.ToString(),
        m.HomeGoals, m.AwayGoals, m.CreatedAt, m.CompletedAt);
}