using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using domain.src.models;
// using infrastructure.src.persistence;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentsController(AppDbContext context)
    {
        _context = context;
    }

    // POST: api/students
    [HttpPost]
    public async Task<IActionResult> RegisterStudent(
        [FromBody] CreateStudentDto request)
    {
        var student = new Student
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email
        };

        _context.Students.Add(student);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetStudent),
            new { studentId = student.Id },
            new
            {
                message = "Student registered successfully",
                student
            });
    }

    // POST: api/students/{studentId}/profile
    [HttpPost("{studentId:guid}/profile")]
    public async Task<IActionResult> CreateProfile(
        Guid studentId,
        [FromBody] CreateStudentProfileDto request)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.Id == studentId);

        if (student is null)
            return NotFound("Student not found");

        var existingProfile = await _context.StudentProfiles
            .AnyAsync(p => p.StudentId == studentId);

        if (existingProfile)
            return Conflict("This student already has a profile");

        var profile = new StudentProfile
        {
            StudentId = studentId,
            Address = request.Address,
            PhoneNumber = request.PhoneNumber,
            Bio = request.Bio
        };

        _context.StudentProfiles.Add(profile);

        var profres= new StudentProfileDtores
        {
            Address=profile.Address,
            PhoneNumber=profile.PhoneNumber,
            Bio=profile.Bio
        };

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Student profile created successfully",
            profile=profres
        });
    }

    // GET: api/students/{studentId}
    [HttpGet("{studentId:guid}")]
    public async Task<IActionResult> GetStudent(Guid studentId)
    {
        var student = await _context.Students
            .Include(s => s.StudentProfile)
            .FirstOrDefaultAsync(s => s.Id == studentId);

        if (student is null)
            return NotFound("Student not found");

        
        var studentres= new Studentresdto
        {
            FirstName=student.FirstName,
            LastName=student.LastName,
            Email=student.Email,
            StudentProfile=new StudentProfileDtores
            {
                Address=student.StudentProfile.Address,
                PhoneNumber=student.StudentProfile.PhoneNumber,
                Bio=student.StudentProfile.Bio
            }
        };

        return Ok(studentres);
    }
}