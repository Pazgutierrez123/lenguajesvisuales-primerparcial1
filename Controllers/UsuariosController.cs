using CitasMedicas.Data;
using CitasMedicas.Models;
using CitasMedicas.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitasMedicas.Controllers
{
    // DTOs simples para request
    public record RegisterDto(string Nombre, string Email, string Password);
    public record LoginDto(string Email, string Password);

    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IJwtService _jwt;
        private readonly IConfiguration _config;

        public UsuariosController(ApplicationDbContext db, IJwtService jwt, IConfiguration config)
        {
            _db = db;
            _jwt = jwt;
            _config = config;
        }

        /// <summary>
        /// Registro de usuario (público).
        /// </summary>
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Email y Password son obligatorios." });

            var exists = await _db.Usuarios.AnyAsync(u => u.Email == dto.Email);
            if (exists)
                return BadRequest(new { message = "El email ya está registrado." });

            var user = new Usuario
            {
                Nombre = dto.Nombre.Trim(),
                Email = dto.Email.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _db.Usuarios.Add(user);
            await _db.SaveChangesAsync();

            // 201 Created con datos básicos (sin exponer hash)
            return CreatedAtAction(nameof(Register), new { id = user.Id }, new
            {
                user.Id,
                user.Nombre,
                user.Email
            });
        }

        /// <summary>
        /// Login (público). Devuelve JWT + fecha de expiración + duración en minutos.
        /// </summary>
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Email y Password son obligatorios." });

            var user = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized(new { message = "Credenciales inválidas." });

            var (token, expiresAtUtc) = _jwt.GenerateToken(user);

            // duración configurada (por defecto 60 si no está seteada)
            var duration = 60;
            if (int.TryParse(_config["Jwt:ExpireMinutes"], out var cfgMinutes) && cfgMinutes > 0)
                duration = cfgMinutes;

            return Ok(new
            {
                token,
                expiresAt = expiresAtUtc,   // UTC
                durationMinutes = duration
            });
        }
    }
}
