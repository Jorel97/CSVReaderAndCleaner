namespace DuplicateClientsCleanup;

public class Account
{
    public ClientModel ClientObj { get; set; } = new();
    public string AccountNumber { get; set; } = "";
    public bool ShouldDelete { get; set; }
}
