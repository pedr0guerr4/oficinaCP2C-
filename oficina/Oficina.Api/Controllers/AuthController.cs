using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Oficina.Api.Data;
using System.Threading.Tasks;

namespace Oficina.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(OficinaContext db) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var u = await db.Usuarios.FirstOrDefaultAsync(x => x.Username == dto.Username);
        if (u != null && BCrypt.Net.BCrypt.Verify(dto.Password, u.PasswordHash))
            return Ok(); // 200 basta para MVC saber que logou
        return Unauthorized();
    }
    public record LoginDto(string Username, string Password);
}
