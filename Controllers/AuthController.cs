using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using MatriProfileService.Data;
using MatriProfileService.Dtos;
using MatriProfileService.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace MatriProfileService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
    {
    private readonly MatriProfileDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(MatriProfileDbContext db, IConfiguration config)
        {
        _db = db;
        _config = config;
        }

    // POST api/auth/register
    [HttpPost("register")]
    [Consumes("application/json")]
    public async Task<IActionResult> Register([FromBody] RegisterMatriUser req)
        {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var email = req.Email.Trim().ToLowerInvariant();

        var exists = await _db.MatriUsers.AnyAsync(u => u.Email == email);
        if (exists) return Conflict(new { error = "Email already registered." });

        var user = new MatriAppUser
            {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Role = "User"
            };

        _db.MatriUsers.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new { message = "User registered successfully." });
        }

    // POST api/auth/login
    [HttpPost("login")]
    [Consumes("application/json")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest req)
        {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var email = req.Email.Trim().ToLowerInvariant();
        var user = await _db.MatriUsers.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null) return Unauthorized(new { error = "Invalid email or password." });

        var ok = BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash);
        if (!ok) return Unauthorized(new { error = "Invalid email or password." });

        var (token, expires) = CreateJwt(user);

        return Ok(new AuthResponse
            {
            Token = token,
            ExpiresAtUtc = expires
            });
        }

    private (string token, DateTime expiresAtUtc) CreateJwt(MatriAppUser user)
        {
        var jwt = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expires = DateTime.UtcNow.AddHours(2);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Role, user.Role),
        };

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expires);
        }
    }
