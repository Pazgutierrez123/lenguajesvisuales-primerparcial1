using CitasMedicas.Data;
using CitasMedicas.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitasMedicas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EspecialidadesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public EspecialidadesController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _db.Especialidades.Include(e => e.MedicoEspecialidades).AsNoTracking().ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await _db.Especialidades.Include(e => e.MedicoEspecialidades).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return entity is null ? NotFound() : Ok(entity);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Especialidad especialidad)
        {
            _db.Especialidades.Add(especialidad);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = especialidad.Id }, especialidad);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] Especialidad especialidad)
        {
            if (id != especialidad.Id) return BadRequest();
            _db.Entry(especialidad).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Especialidades.FindAsync(id);
            if (entity is null) return NotFound();
            _db.Especialidades.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
