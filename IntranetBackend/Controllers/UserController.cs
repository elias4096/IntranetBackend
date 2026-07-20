using IntranetBackend.DTOs;
using IntranetBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace IntranetBackend.Controllers;

[ApiController]
[Route("/api/users")]
public class UserController : ControllerBase
{
    private readonly UserService _userService;

    public UserController(UserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<List<UserResponse>>> GetUsers()
    {
        return Ok(await _userService.GetAllAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserResponse>> GetUser(Guid id)
    {
        UserResponse user = await _userService.GetAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<UserResponse>> CreateUser(CreateUserRequest request)
    {
        UserResponse user = await _userService.CreateAsync(request);

        if (user == null)
        {
            NotFound();
        }

        return Created("", user);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UserResponse>> UpdateUser(Guid id, UpdateUserRequest request)
    {
        UserResponse user = await _userService.UpdateAsync(id, request);

        if (user == null)
        {
            return NotFound();
        }

        return Ok(user);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<UserResponse>> DeleteUser(Guid id)
    {
        if (await _userService.DeleteAsync(id) == false)
        {
            return NotFound();
        }

        return Ok();
    }
}
