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
    public ActionResult<List<UserResponse>> GetUsers()
    {
        return Ok(_userService.GetAll());
    }

    [HttpPost]
    public ActionResult<UserResponse> CreateUser(CreateUserRequest request)
    {
        return Created("", _userService.Create(request));
    }
}