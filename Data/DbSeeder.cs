using CitasMedicas.Models;
using Microsoft.EntityFrameworkCore;

namespace CitasMedicas.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext db)
        {
            if (!await db.Usuarios.AnyAsync())
            {
                db.Usuarios.Add(new Usuario
                {
                    Nombre = "Admin",
                    Email = "admin@demo.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456")
                });
            }

            if (!await db.Especialidades.AnyAsync())
            {
                db.Especialidades.AddRange(
                    new Especialidad { Nombre = "Clínica Médica" },
                    new Especialidad { Nombre = "Pediatría" },
                    new Especialidad { Nombre = "Dermatología" }
                );
            }

            if (!await db.Medicos.AnyAsync())
            {
                db.Medicos.AddRange(
                    new Medico { Nombre = "Dra. Gómez" },
                    new Medico { Nombre = "Dr. Ruiz" }
                );
            }

            if (!await db.Pacientes.AnyAsync())
            {
                db.Pacientes.AddRange(
                    new Paciente { Nombre = "Paz Gutierrez", Documento = "1234567" },
                    new Paciente { Nombre = "Juan Perez", Documento = "7654321" }
                );
            }

            await db.SaveChangesAsync();

            var med = await db.Medicos.FirstAsync();
            var esp = await db.Especialidades.FirstAsync();
            if (!await db.Set<MedicoEspecialidad>().AnyAsync(me => me.MedicoId == med.Id && me.EspecialidadId == esp.Id))
            {
                db.Add(new MedicoEspecialidad { MedicoId = med.Id, EspecialidadId = esp.Id });
            }

            if (!await db.Citas.AnyAsync())
            {
                var p = await db.Pacientes.FirstAsync();
                var m = await db.Medicos.FirstAsync();
                db.Citas.Add(new Cita
                {
                    Fecha = DateTime.Now.AddDays(1),
                    Motivo = "Control general",
                    PacienteId = p.Id,
                    MedicoId = m.Id
                });
            }

            await db.SaveChangesAsync();
        }
    }
}
