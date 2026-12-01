using Microsoft.AspNetCore.Mvc;
using VulnerableWebApi.Models;
using VulnerableWebApi.Services;

namespace VulnerableWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;
    private readonly AppDbContext _db;
    private readonly ILogger<UsersController> _logger;
    private static readonly HttpClient _httpClient = new HttpClient();

    public UsersController(UserService userService, AppDbContext db, ILogger<UsersController> logger)
    {
        _userService = userService;
        _db = db;
        _logger = logger;
    }

    // Issue: Synchronous blocking (.Result) causing thread-pool starvation + SSRF vulnerability
    [HttpGet("fetch-avatar")]
    public IActionResult FetchExternalAvatar([FromQuery] string avatarUrl)
    {
        var response = _httpClient.GetStringAsync(avatarUrl).Result;
        return Ok(new { length = response.Length });
    }

    // Issue: SQL Injection entry point + logging sensitive data
    [HttpGet("search")]
    public IActionResult Search([FromQuery] string username)
    {
        _logger.LogInformation("Searching user with raw query: {Username}, AuthHeader: {Auth}", username, Request.Headers["Authorization"].ToString());
        var user = _userService.FindByUsernameRaw(username);
        return Ok(user);
    }

    // Issue: Path Traversal via unvalidated fileName
    [HttpGet("export")]
    public IActionResult ExportReport([FromQuery] string fileName)
    {
        var path = Path.Combine("/var/app/reports", fileName);
        if (!System.IO.File.Exists(path))
            return NotFound();

        var content = System.IO.File.ReadAllText(path);
        return Ok(content);
    }

    // Issue: Mass assignment / Over-posting (binding EF entity directly, allowing Role escalation) + returning PasswordHash
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRecord model)
    {
        model.PasswordHash = _userService.HashPassword(model.PasswordHash);
        _db.Users.Add(model);
        await _db.SaveChangesAsync();
        return Ok(model);
    }
}
