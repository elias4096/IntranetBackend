namespace IntranetBackend.Models;

public record User(Guid Id, string DisplayName = "", string Email = "");
