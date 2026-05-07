using BookingApplication1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly Db _db;

    public AuthController(Db db)
    {
        _db = db;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Dati mancanti");
        }

        using var conn = _db.GetConnection();
        await conn.OpenAsync();

        var check = new MySqlCommand(
            "SELECT COUNT(*) FROM users WHERE email = @Email",
            conn
        );

        check.Parameters.AddWithValue("@Email", request.Email);

        var exists = Convert.ToInt32(await check.ExecuteScalarAsync());

        if (exists > 0)
        {
            return BadRequest("Utente già esistente");
        }

        var cmd = new MySqlCommand(
            "INSERT INTO users (email, password) VALUES (@Email, @Password)",
            conn
        );

        cmd.Parameters.AddWithValue("@Email", request.Email);
        cmd.Parameters.AddWithValue("@Password", request.Password);

        await cmd.ExecuteNonQueryAsync();

        return Ok("Registrazione completata");
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] UserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Dati mancanti");
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("chiave_super_sicura_123456789_ABCDEF_987654321")
        );

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, request.Email)
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(tokenString);
    }

    // NUOVO: endpoint protetto per testare JWT
    [Authorize]
    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        var userEmail = User.FindFirst(ClaimTypes.Name)?.Value;
        return Ok(new { email = userEmail, message = "Token valido!" });
    }
}

public class UserRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}