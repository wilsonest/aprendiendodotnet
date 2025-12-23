using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Aprendiendo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AprendiendoApi : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLogin user)
        {
            if (user.username == "wilson" && user.password == "123456")
            {
                var token = GenerateJwtToken(user.username);
                return Ok(new { token });
            }

            return Unauthorized();
        }

        private string GenerateJwtToken(string username)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // 🔑 Usa una clave más larga (mínimo 16 caracteres)
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("x!3fL9@rP6mT#zV1qN2kD8cS4jG7yB0uW$H^R5aE"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "localhost7132",
                audience: "localhost7132",
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public IActionResult GetValues()
        {
            return Ok(new string[] { "value1", "value2" });
        }
    }

    // 👇 Asegúrate de tener esta clase para recibir el JSON del login
    public class UserLogin
    {
        public string? username { get; set; }
        public string? password { get; set; }
    }
}
