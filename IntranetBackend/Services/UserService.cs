using IntranetBackend.DTOs;
using IntranetBackend.Models;

namespace IntranetBackend.Services;

public class UserService
{
    private static readonly List<User> _users = [];

    public List<UserResponse> GetAll()
    {
        return _users.Select(x => new UserResponse(x.DisplayName, x.Email)).ToList();
    }

    public UserResponse Create(CreateUserRequest request)
    {
        User user = new User(Guid.NewGuid(), request.DisplayName, request.Email);
        _users.Add(user);
        return new UserResponse(user.DisplayName, user.Email);
    }
}
