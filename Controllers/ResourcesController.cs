using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CookieAuthAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ResourcesController : ControllerBase
{
    private readonly ILogger<ResourcesController> _logger;

    public ResourcesController(ILogger<ResourcesController> logger)
    {
        _logger = logger;
    }

    [HttpGet("public")]
    public IActionResult GetPublicResource()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        _logger.LogInformation("User {UserId} accessed public resource", userId);
        
        return Ok(new 
        { 
            message = "This is accessible by any authenticated user",
            data = "Public resource data"
        });
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminResource()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        _logger.LogInformation("Admin {UserId} accessed admin resource", userId);
        
        return Ok(new 
        { 
            message = "This is accessible only by admins",
            data = "Sensitive admin data"
        });
    }

    [HttpGet("manager")]
    [Authorize(Roles = "Manager,Admin")]
    public IActionResult GetManagerResource()
    {
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        
        return Ok(new 
        { 
            message = $"Accessible by Manager or Admin (you are: {role})",
            data = "Manager-level data"
        });
    }

    [HttpGet("reports")]
    [Authorize(Policy = "CanViewReports")]
    public IActionResult GetReports()
    {
        return Ok(new 
        { 
            message = "Reports available to users with ViewReports permission",
            reports = new[] { "Q1 Report", "Q2 Report", "Annual Report" }
        });
    }

    [HttpPost("critical")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "CanViewReports")]
    public IActionResult PerformCriticalOperation([FromBody] object data)
    {
        return Ok(new { message = "Critical operation completed successfully" });
    }

    [HttpDelete("user/{targetUserId}")]
    public IActionResult DeleteUser(string targetUserId)
    {
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var isAdmin = User.IsInRole("Admin");

        if (currentUserId != targetUserId && !isAdmin)
        {
            return Forbid();
        }

        _logger.LogWarning("User {CurrentUserId} deleted user {TargetUserId}", currentUserId, targetUserId);
        
        return Ok(new { message = $"User {targetUserId} deleted successfully" });
    }

    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult HealthCheck()
    {
        return Ok(new 
        { 
            status = "healthy",
            authenticated = User.Identity?.IsAuthenticated ?? false
        });
    }
}