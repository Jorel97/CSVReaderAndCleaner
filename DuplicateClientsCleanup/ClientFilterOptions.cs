namespace DuplicateClientsCleanup;

public sealed class ClientFilterOptions
{
    public string CsvPath { get; init; } = @"C:\rawnew.csv";
    public IReadOnlyCollection<CleanupStatus> Statuses { get; init; } = Array.Empty<CleanupStatus>();
    public IReadOnlyCollection<string> Tags { get; init; } = Array.Empty<string>();
    public IReadOnlyCollection<string> Difficulties { get; init; } = Array.Empty<string>();
    public string? AccountNumber { get; init; }
    public string? NameContains { get; init; }

    public static ClientFilterOptions Parse(string[] args)
    {
        var csvPath = @"C:\rawnew.csv";
        var statuses = new List<CleanupStatus>();
        var tags = new List<string>();
        var difficulties = new List<string>();
        string? accountNumber = null;
        string? nameContains = null;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            var keyValue = SplitArg(arg);
            var key = keyValue.Key;
            var value = keyValue.Value;

            if (value is null && IsOptionWithValue(key) && i + 1 < args.Length)
            {
                value = args[++i];
            }

            switch (key)
            {
                case "--csv":
                    csvPath = RequireValue(key, value);
                    break;
                case "--status":
                    statuses.AddRange(ParseStatuses(RequireValue(key, value)));
                    break;
                case "--tag":
                case "--tags":
                    tags.AddRange(ParseList(RequireValue(key, value)));
                    break;
                case "--difficulty":
                    difficulties.AddRange(ParseList(RequireValue(key, value)));
                    break;
                case "--account":
                    accountNumber = RequireValue(key, value);
                    break;
                case "--name":
                    nameContains = RequireValue(key, value);
                    break;
            }
        }

        return new ClientFilterOptions
        {
            CsvPath = csvPath,
            Statuses = statuses.Distinct().ToArray(),
            Tags = tags.Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),
            Difficulties = difficulties.Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),
            AccountNumber = accountNumber,
            NameContains = nameContains
        };
    }

    private static KeyValuePair<string, string?> SplitArg(string arg)
    {
        var index = arg.IndexOf('=', StringComparison.Ordinal);
        return index < 0
            ? new KeyValuePair<string, string?>(arg, null)
            : new KeyValuePair<string, string?>(arg[..index], arg[(index + 1)..]);
    }

    private static bool IsOptionWithValue(string key)
    {
        return key is "--csv" or "--status" or "--tag" or "--tags" or "--difficulty" or "--account" or "--name";
    }

    private static string RequireValue(string key, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{key} requires a value.");
        }

        return value;
    }

    private static IEnumerable<CleanupStatus> ParseStatuses(string value)
    {
        foreach (var item in ParseList(value))
        {
            if (!Enum.TryParse<CleanupStatus>(item, ignoreCase: true, out var status))
            {
                throw new ArgumentException($"Unknown status '{item}'. Use keep, review, or delete.");
            }

            yield return status;
        }
    }

    private static IEnumerable<string> ParseList(string value)
    {
        return value
            .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(item => item.ToLowerInvariant());
    }
}
