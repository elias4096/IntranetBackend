using IntranetBackend.Data;
using IntranetBackend.DTOs;
using IntranetBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace IntranetBackend.Services;

public class UserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<UserResponse>> GetAllAsync()
    {
        return await _db.Users.Select(x => new UserResponse(x.Id, x.DisplayName, x.Email)).ToListAsync();
    }

    public async Task<UserResponse> CreateAsync(CreateUserRequest request)
    {
        User user = new User(Guid.NewGuid(), request.DisplayName, request.Email);
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return new UserResponse(user.Id, user.DisplayName, user.Email);
    }
}
