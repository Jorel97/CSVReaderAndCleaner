namespace DuplicateClientsCleanup;

public static class ClientCleanupPlanner
{
    public static IReadOnlyList<ClientDecision> BuildDecisions(Dictionary<string, List<ClientModel>> clientsByAccount)
    {
        var decisions = new List<ClientDecision>();

        foreach (var account in clientsByAccount)
        {
            var clients = account.Value;
            var totalCount = clients.Count;
            var clientsWithoutTask = clients.Count(client => client.TaskId == 0);
            var clientsWithTask = clients.Count(client => client.TaskId != 0);
            var areNamesSimilar = Helper.CheckSimilarNames(clients);

            foreach (var client in clients)
            {
                var status = ResolveStatus(client, totalCount, clientsWithTask, clientsWithoutTask, areNamesSimilar);
                decisions.Add(new ClientDecision(client, status, ResolveDifficulty(status, client, areNamesSimilar), BuildTags(client, areNamesSimilar)));
            }
        }

        return decisions;
    }

    private static CleanupStatus ResolveStatus(ClientModel client, int totalCount, int clientsWithTask, int clientsWithoutTask, bool areNamesSimilar)
    {
        if (clientsWithTask == totalCount)
        {
            return CleanupStatus.Review;
        }

        if (clientsWithoutTask == totalCount)
        {
            return client.IsLinked.Equals("N", StringComparison.OrdinalIgnoreCase) && areNamesSimilar
                ? CleanupStatus.Delete
                : CleanupStatus.Keep;
        }

        return client.TaskId == 0 && areNamesSimilar ? CleanupStatus.Delete : CleanupStatus.Keep;
    }

    private static string ResolveDifficulty(CleanupStatus status, ClientModel client, bool areNamesSimilar)
    {
        if (status == CleanupStatus.Review || !areNamesSimilar)
        {
            return "advanced";
        }

        if (status == CleanupStatus.Delete && client.IsLinked.Equals("N", StringComparison.OrdinalIgnoreCase))
        {
            return "beginner";
        }

        return "intermediate";
    }

    private static IReadOnlyCollection<string> BuildTags(ClientModel client, bool areNamesSimilar)
    {
        var tags = new SortedSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            client.IsLinked.Equals("Y", StringComparison.OrdinalIgnoreCase) ? "linked" : "unlinked",
            client.TaskId == 0 ? "no-task" : "has-task",
            areNamesSimilar ? "similar-name" : "name-mismatch"
        };

        if (!string.IsNullOrWhiteSpace(client.LinkedAccountNumber))
        {
            tags.Add("linked-account");
        }

        return tags;
    }
}
