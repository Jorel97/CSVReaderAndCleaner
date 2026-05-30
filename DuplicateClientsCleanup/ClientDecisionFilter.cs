namespace DuplicateClientsCleanup;

public static class ClientDecisionFilter
{
    public static IEnumerable<ClientDecision> Apply(IEnumerable<ClientDecision> decisions, ClientFilterOptions options)
    {
        return decisions.Where(decision => Matches(decision, options));
    }

    private static bool Matches(ClientDecision decision, ClientFilterOptions options)
    {
        if (options.Statuses.Count > 0 && !options.Statuses.Contains(decision.Status))
        {
            return false;
        }

        if (options.Tags.Count > 0 && !options.Tags.All(tag => decision.Tags.Contains(tag, StringComparer.OrdinalIgnoreCase)))
        {
            return false;
        }

        if (options.Difficulties.Count > 0 && !options.Difficulties.Contains(decision.Difficulty, StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(options.AccountNumber) &&
            !decision.Client.AccountNumber.Contains(options.AccountNumber, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(options.NameContains) &&
            !decision.Client.FullName.Contains(options.NameContains, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return true;
    }
}
