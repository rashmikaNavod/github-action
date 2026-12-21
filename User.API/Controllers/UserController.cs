using Microsoft.AspNetCore.Mvc;

namespace github_action_demo.Controllers;
using User.Services;

[ApiController]
[Route("api/users")]
public class UserController(IUserService userService) : Controller
{
    [HttpGet]
    public IActionResult GetUsers()
    {
        var users = userService.GetAllUsers();
        return Ok(users);
    }
}