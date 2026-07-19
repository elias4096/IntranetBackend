namespace IntranetBackend.DTOs;

public record CreateUserRequest(string DisplayName = "", string Email = "");
