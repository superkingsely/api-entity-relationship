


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
    public async Task<IActionResult> Register(
        [FromBody] CreateUserDto user)
    {
        // Get the Admin role from the database
        var userRole = await dbContext.Roles
            .FirstOrDefaultAsync(r => r.Name == "User");

        if (userRole == null)
            return NotFound("User role does not exist.");

        // Map DTO to User entity
        var newUser = user.MapToUser();

        // Assign User role
        newUser.userRoles = new List<UserRole>
        {
            new UserRole
            {
                RoleId = userRole.Id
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
            message = "User registered successfully!",
            user = userres,
            roles=newUser.userRoles.Select(ur=>ur.Role.Name).ToList()
        });
    }



}