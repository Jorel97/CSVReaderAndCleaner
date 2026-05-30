namespace DuplicateClientsCleanup;

public sealed record ClientDecision(
    ClientModel Client,
    CleanupStatus Status,
    string Difficulty,
    IReadOnlyCollection<string> Tags);
