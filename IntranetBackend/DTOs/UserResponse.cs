namespace IntranetBackend.DTOs;

public record UserResponse(Guid Id, string Email = "", string DisplayName = "");
