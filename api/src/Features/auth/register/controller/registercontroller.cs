


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class RegisterController : ControllerBase
{
    private readonly AppDbContext dbContext;

    public RegisterController(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpPost("admin/register-user")]
    public async Task<IActionResult> RegisterAdmin(
        [FromBody] CreateUserDto user)
    {
        // Get the Admin role from the database
        var adminRole = await dbContext.Roles
            .FirstOrDefaultAsync(r => r.Name == "Admin");

        if (adminRole == null)
            return NotFound("Admin role does not exist.");

        // Map DTO to User entity
        var newUser = user.MapToUser();

        // Assign Admin role
        newUser.userRoles = new List<UserRole>
        {
            new UserRole
            {
                RoleId = adminRole.Id
            }
        };

        // Save user
        dbContext.Users.Add(newUser);

        await dbContext.SaveChangesAsync();

        var userres = new
        {
            Name=newUser.Name,
            Email=newUser.Email,
            Id=newUser.Id
        };

        return Ok(new
        {
            message = "Admin registered successfully!",
            user = userres,
            roles=newUser.userRoles.Select(ur=>ur.Role.Name).ToList()
        });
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