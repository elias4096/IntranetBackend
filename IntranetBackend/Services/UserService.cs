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

    /// <summary>
    /// 
    /// </summary>
    /// <returns>List of all users.</returns>
    public async Task<List<UserResponse>> GetAllAsync()
    {
        return await _db.Users.Select(x => new UserResponse(x.Id, x.DisplayName, x.Email)).ToListAsync();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns>User with matching id on ok, null if user not found.</returns>
    public async Task<UserResponse> GetAsync(Guid id)
    {
        User? user = await _db.Users.FirstOrDefaultAsync(x => x.Id == id);

        if (user == null)
        {
            return null!;
        }

        return new UserResponse(user.Id, user.Email, user.DisplayName);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request"></param>
    /// <returns>Created user on ok, null is user not found.</returns>
    public async Task<UserResponse> CreateAsync(CreateUserRequest request)
    {
        if (await _db.Users.FirstOrDefaultAsync(x => x.Email == request.Email) != null)
        {
            return null!;
        }

        User user = new User(request.DisplayName, request.Email);
        _db.Users.Add(user);

        await _db.SaveChangesAsync();
        return new UserResponse(user.Id, user.Email, user.DisplayName);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="request"></param>
    /// <returns>Updated user on ok, null if user not found.</returns>
    public async Task<UserResponse> UpdateAsync(Guid id, UpdateUserRequest request)
    {
        User? user = await _db.Users.FirstOrDefaultAsync(x => x.Id == id);

        if (user == null)
        {
            return null!;
        }

        user.DisplayName = request.DisplayName;

        await _db.SaveChangesAsync();
        return new UserResponse(user.Id, user.Email, user.DisplayName);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns>True on ok, false if user not found.</returns>
    public async Task<bool> DeleteAsync(Guid id)
    {
        User? user = await _db.Users.FirstOrDefaultAsync(x => x.Id == id);

        if (user == null)
        {
            return false;
        }

        _db.Users.Remove(user);

        await _db.SaveChangesAsync();
        return true;
    }
}
