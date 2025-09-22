# CitasMedicas (ASP.NET Core 8 + EF Core + SQL Server + JWT)

## Pasos
1) Abrir `CitasMedicas.csproj` en VS2022
2) Editar `appsettings.json` → ConnectionStrings:DefaultConnection
3) En Consola de Administrador de Paquetes:
```
Add-Migration InitialCreate
Update-Database
```
4) Ejecutar (F5). Swagger se abre con botón **Authorize** (Bearer).

### Usuarios de prueba (Seeder)
- admin@demo.com / 123456

### Endpoints
- /api/Usuarios/register, /api/Usuarios/login
- /api/Pacientes (GET/GET{id}) + [Authorize] en POST/PUT/DELETE
- /api/Medicos  (GET/GET{id}) + [Authorize] en POST/PUT/DELETE
- /api/Especialidades (GET/GET{id}) + [Authorize] en POST/PUT/DELETE
- /api/Citas (GET/GET{id}) + [Authorize] en POST/PUT/DELETE
