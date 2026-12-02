

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    public TestController()
    {
        
    }
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Test API is working!");
    }
}