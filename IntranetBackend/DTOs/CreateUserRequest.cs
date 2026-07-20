namespace IntranetBackend.DTOs;

public record CreateUserRequest(string Email = "", string DisplayName = "");
