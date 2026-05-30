using DuplicateClientsCleanup;

var options = ClientFilterOptions.Parse(args);
var clientDict = new Dictionary<string, List<ClientModel>>(StringComparer.OrdinalIgnoreCase);

Helper.ParseCsv(clientDict, options.CsvPath);

var decisions = ClientCleanupPlanner.BuildDecisions(clientDict);
var filteredDecisions = ClientDecisionFilter.Apply(decisions, options).ToList();

PrintGroup("Records to Keep", filteredDecisions, CleanupStatus.Keep);
PrintGroup("Records to Review", filteredDecisions, CleanupStatus.Review);
PrintGroup("Number of Clients to Delete", filteredDecisions, CleanupStatus.Delete);

Console.WriteLine("-------------------------------------------------");
Console.WriteLine("Delete Query");
var deleteIds = filteredDecisions
    .Where(decision => decision.Status == CleanupStatus.Delete)
    .Select(decision => decision.Client.ClientId.ToString());
Console.WriteLine($"delete from client_master where client_id in ({string.Join(",", deleteIds)})");
Console.WriteLine("-------------------------------------------------");

static void PrintGroup(string heading, IEnumerable<ClientDecision> decisions, CleanupStatus status)
{
    var group = decisions.Where(decision => decision.Status == status).ToList();
    Console.WriteLine($"{heading} {group.Count}");

    foreach (var decision in group)
    {
        var client = decision.Client;
        Console.WriteLine(
            $" Client ID : {client.ClientId} | Name: {client.LastCorpName} | Account number : {client.AccountNumber} | Task ID : {client.TaskId} | Tags: {string.Join(",", decision.Tags)} | Difficulty: {decision.Difficulty}");
    }
}
