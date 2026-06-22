using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Helpers;
using Dapper;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskManagerAPI.Data;
using Microsoft.AspNetCore.Authorization;
using TaskManagerAPI.DTOs;
using System.Data;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly DbConnectionFactory _dbConnectionFactory;
    private readonly string _jwtKey = "super-secret-key-123"; // use config in real project

    public AuthController(DbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        using var connection = _dbConnectionFactory.CreateConnection();

        // 1️⃣ Hash password
        var hashedPassword = PasswordHelper.HashPassword(dto.Password, out byte[] salt);

        // 2️⃣ Insert user
        await connection.ExecuteAsync(
            "sp_RegisterUser",
            new { dto.Username, dto.Email, PasswordHash = hashedPassword, PasswordSalt = salt },
            commandType: System.Data.CommandType.StoredProcedure
        );

        return Ok("User registered successfully");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        using var connection = _dbConnectionFactory.CreateConnection();

        // 1️⃣ Get user by email
        var user = await connection.QuerySingleOrDefaultAsync<User>(
            "sp_GetUserByEmail",
            new { dto.Email },
            commandType: System.Data.CommandType.StoredProcedure
        );

        if (user == null)
            return Unauthorized("Invalid email or password");

        // 2️⃣ Verify password
        bool valid = PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash, user.PasswordSalt);
        if (!valid)
            return Unauthorized("Invalid email or password");

        // 3️⃣ Generate JWT
        var claims = new[]
        {
            new Claim("id", user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds
        );

        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
    }
    [Authorize]
    [HttpPut("update")]
    public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto dto)
    {
        int userId = int.Parse(User.FindFirst("id")?.Value); // logged-in user

        // If updating password, hash it
        string? hashedPassword = null;
        byte[]? salt = null;
        if (!string.IsNullOrEmpty(dto.Password))
        {
            hashedPassword = PasswordHelper.HashPassword(dto.Password, out byte[] s);
            salt = s;
        }

        using var connection = _dbConnectionFactory.CreateConnection();

        await connection.ExecuteAsync(
            "sp_UpdateUser",
            new
            {
                Id = userId,
                dto.Username,
                dto.Email,
                PasswordHash = hashedPassword,
                PasswordSalt = salt
            },
            commandType: CommandType.StoredProcedure
        );

        return Ok(new { message = "User updated successfully" });
    }
}