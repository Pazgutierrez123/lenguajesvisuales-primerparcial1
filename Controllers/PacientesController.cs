using CitasMedicas.Data;
using CitasMedicas.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitasMedicas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public PacientesController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _db.Pacientes.AsNoTracking().ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await _db.Pacientes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return entity is null ? NotFound() : Ok(entity);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Paciente paciente)
        {
            _db.Pacientes.Add(paciente);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = paciente.Id }, paciente);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] Paciente paciente)
        {
            if (id != paciente.Id) return BadRequest();
            _db.Entry(paciente).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Pacientes.FindAsync(id);
            if (entity is null) return NotFound();
            _db.Pacientes.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
