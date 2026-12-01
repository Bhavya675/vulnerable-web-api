using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using VulnerableWebApi.Models;

namespace VulnerableWebApi.Services;

public class UserService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public UserService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    // Issue: SQL Injection via string interpolation in raw SQL query
    public UserRecord FindByUsernameRaw(string username)
    {
        var connStr = _config.GetConnectionString("DefaultConnection");
        using var conn = new SqlConnection(connStr);
        conn.Open();

        var cmd = new SqlCommand($"SELECT TOP 1 Id, Username, Email, Role FROM Users WHERE Username = '{username}'", conn);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new UserRecord
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                Email = reader.GetString(2),
                Role = reader.GetString(3)
            };
        }
        return null;
    }

    // Issue: Weak cryptographic hash (MD5) without salt for passwords
    public string HashPassword(string password)
    {
        using var md5 = MD5.Create();
        var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}

public class AuditBackgroundLogger
{
    private readonly UserService _userService;

    // Issue: Captive dependency (Scoped service injected into Singleton)
    public AuditBackgroundLogger(UserService userService)
    {
        _userService = userService;
    }

    public void Log(string message) => Console.WriteLine($"[AUDIT] {message}");
}
