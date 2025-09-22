using System;

namespace CitasMedicas.Services
{
    public interface IJwtService
    {
        /// <summary>
        /// Genera un JWT HS256 para el usuario indicado y devuelve el token junto con su fecha de expiración (UTC).
        /// </summary>
        (string token, DateTime expiresAtUtc) GenerateToken(CitasMedicas.Models.Usuario user);
    }
}
