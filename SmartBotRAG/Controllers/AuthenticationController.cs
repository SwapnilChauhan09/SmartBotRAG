using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SmartBotRAG.Api.Contracts.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SmartBotRAG.Api.Host.Controllers
{
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IConfiguration _config;

        public AuthenticationController(IConfiguration config)
        {
            _config = config;
        }

        /// <summary>
        /// Authenticates the user and returns a token if the credentials are valid.
        /// </summary>
        /// <param name="login">Login credentials including username and password.</param>
        /// <returns>Token or invalid credentials.</returns>
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequestModel login)
        {
            var userRoles = GetRolesForUser(login.UserName, login.Password);

            if (userRoles.Any())
            {
                var token = GenerateToken(login.UserName, userRoles);
                return Ok(new { token });
            }

            return Unauthorized("Invalid credentials");
        }

        /// <summary>
        /// Returns dummy roles for the user. Replace with real role lookup later.
        /// </summary>
        private List<string> GetRolesForUser(string username, string password)
        {
            // Dummy hard-coded users & roles
            var users = new Dictionary<string, (string Password, List<string> Roles)>
            {
                { "admin", ("admin123", new List<string> { "Admin", "User" }) },
                { "user",  ("user123",  new List<string> { "User" }) },
                { "hr",    ("hr123",    new List<string> { "HR" }) }
            };

            if (users.TryGetValue(username, out var info) && info.Password == password)
            {
                return info.Roles;
            }

            return new List<string>(); // empty if invalid credentials
        }

        /// <summary>
        /// Generates a JWT token for the specified username and roles.
        /// </summary>
        private string GenerateToken(string username, List<string> roles)
        {
            var jwtSettings = _config.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Add claims including roles
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Add roles as multiple claims
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpiryMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
