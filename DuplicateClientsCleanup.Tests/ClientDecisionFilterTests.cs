using DuplicateClientsCleanup;
using Xunit;

namespace DuplicateClientsCleanup.Tests;

public class ClientDecisionFilterTests
{
    [Fact]
    public void BuildDecisions_PreservesExistingCleanupRulesWithFilterMetadata()
    {
        var decisions = BuildSampleDecisions();

        var delete = Assert.Single(decisions, decision => decision.Status == CleanupStatus.Delete);
        Assert.Equal(1, delete.Client.ClientId);
        Assert.Equal("beginner", delete.Difficulty);
        Assert.Contains("unlinked", delete.Tags);
        Assert.Contains("no-task", delete.Tags);

        var review = decisions.Where(decision => decision.Status == CleanupStatus.Review).ToList();
        Assert.Equal(2, review.Count);
        Assert.All(review, decision => Assert.Equal("advanced", decision.Difficulty));
    }

    [Fact]
    public void Apply_FiltersByStatusTagsDifficultyAccountAndName()
    {
        var options = new ClientFilterOptions
        {
            Statuses = new[] { CleanupStatus.Delete },
            Tags = new[] { "unlinked", "no-task" },
            Difficulties = new[] { "beginner" },
            AccountNumber = "acct-1",
            NameContains = "person"
        };

        var filtered = ClientDecisionFilter.Apply(BuildSampleDecisions(), options).ToList();

        var match = Assert.Single(filtered);
        Assert.Equal(1, match.Client.ClientId);
    }

    [Fact]
    public void Parse_AllowsCommaSeparatedMultiSelectFilters()
    {
        var options = ClientFilterOptions.Parse(new[]
        {
            "--csv=sample.csv",
            "--status=delete,review",
            "--tags",
            "unlinked,no-task",
            "--difficulty",
            "beginner,advanced"
        });

        Assert.Equal("sample.csv", options.CsvPath);
        Assert.Equal(new[] { CleanupStatus.Delete, CleanupStatus.Review }, options.Statuses);
        Assert.Equal(new[] { "unlinked", "no-task" }, options.Tags);
        Assert.Equal(new[] { "beginner", "advanced" }, options.Difficulties);
    }

    private static IReadOnlyList<ClientDecision> BuildSampleDecisions()
    {
        var clients = new Dictionary<string, List<ClientModel>>
        {
            ["acct-1"] = new()
            {
                NewClient(1, "acct-1", "N", 0, "Person"),
                NewClient(2, "acct-1", "Y", 22, "Person")
            },
            ["acct-2"] = new()
            {
                NewClient(3, "acct-2", "N", 15, "Reviewer"),
                NewClient(4, "acct-2", "Y", 16, "Reviewer")
            },
            ["acct-3"] = new()
            {
                NewClient(5, "acct-3", "N", 0, "Mismatch"),
                NewClient(6, "acct-3", "N", 0, "Different")
            }
        };

        return ClientCleanupPlanner.BuildDecisions(clients);
    }

    private static ClientModel NewClient(int id, string account, string linked, int taskId, string lastName)
    {
        return new ClientModel
        {
            ClientId = id,
            FirstName = "Test",
            LastCorpName = lastName,
            AccountNumber = account,
            IsLinked = linked,
            TaskId = taskId
        };
    }
}
