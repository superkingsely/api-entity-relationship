

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    public UserController()
    {
        
    }
    [HttpGet("get-all-users")]
    public async Task<IActionResult> Users()
    {
        return Ok("all users");
    }
}