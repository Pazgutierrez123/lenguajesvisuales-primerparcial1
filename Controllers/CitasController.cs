using CitasMedicas.Data;
using CitasMedicas.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitasMedicas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitasController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public CitasController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get() =>
            Ok(await _db.Citas.Include(c => c.Paciente).Include(c => c.Medico).AsNoTracking().ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await _db.Citas.Include(c => c.Paciente).Include(c => c.Medico).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return entity is null ? NotFound() : Ok(entity);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Cita cita)
        {
            if (!await _db.Pacientes.AnyAsync(p => p.Id == cita.PacienteId))
                return BadRequest(new { message = "PacienteId inválido." });
            if (!await _db.Medicos.AnyAsync(m => m.Id == cita.MedicoId))
                return BadRequest(new { message = "MedicoId inválido." });

            _db.Citas.Add(cita);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = cita.Id }, cita);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] Cita cita)
        {
            if (id != cita.Id) return BadRequest();
            _db.Entry(cita).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Citas.FindAsync(id);
            if (entity is null) return NotFound();
            _db.Citas.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
