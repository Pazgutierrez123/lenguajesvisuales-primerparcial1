using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CitasMedicas.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace CitasMedicas.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _config;

        public JwtService(IConfiguration config)
        {
            _config = config;
        }

        public (string token, DateTime expiresAtUtc) GenerateToken(Usuario user)
        {
            // --- Configuración desde appsettings.json ---
            var issuer = _config["Jwt:Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer not configured");
            var audience = _config["Jwt:Audience"] ?? throw new InvalidOperationException("Jwt:Audience not configured");
            var keyStr = _config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key not configured");
            var minutes = int.TryParse(_config["Jwt:ExpireMinutes"], out var m) ? m : 60;

            // --- Expiración ---
            var expires = DateTime.UtcNow.AddMinutes(minutes);

            // --- Credenciales de firma HS256 ---
            var keyBytes = Encoding.UTF8.GetBytes(keyStr);
            var credentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);

            // --- Claims mínimos recomendados ---
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),             // identificador (sub)
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Email),              // nombre único (email)
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),     // id del token
                // si luego agregas roles/permisos:
                // new Claim(ClaimTypes.Role, "Admin")
            };

            // --- Construcción del token ---
            var jwt = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expires,
                signingCredentials: credentials
            );

            var token = new JwtSecurityTokenHandler().WriteToken(jwt);
            return (token, expires);
        }
    }
}

