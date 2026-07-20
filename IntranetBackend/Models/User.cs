namespace IntranetBackend.Models;

public class User
{
    public User(string email, string displayName)
    {
        Id = Guid.NewGuid();
        Email = email;
        DisplayName = displayName;
    }

    public Guid Id { get; init; }
    public string Email { get; init; } = "";
    public string DisplayName { get; set; } = "";
}
