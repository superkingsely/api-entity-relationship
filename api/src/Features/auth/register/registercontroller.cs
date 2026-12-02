


using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class RegisterController : ControllerBase
{
    private readonly AppDbContext dbContext;

    public RegisterController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    [HttpPost("register-user")]
    public IActionResult RegisterUser([FromBody] CreateUserDto user)
    {
        // Here you can implement the logic to register the user, e.g., save to the database
        // For now, we'll just return a success message with the user details
        var newUser = user.MapToUser();
        dbContext.Users.Add(newUser);
        dbContext.SaveChanges();
        var response = new
        {
            message = "User registered successfully!",
            user = newUser
        };
        return Ok(response);
    }
}