namespace IntranetBackend.DTOs;

public record UserResponse(Guid Id, string DisplayName = "", string Email = "");
