using CitasMedicas.Data;
using CitasMedicas.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CitasMedicas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicosController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public MedicosController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _db.Medicos.Include(m => m.MedicoEspecialidades).AsNoTracking().ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await _db.Medicos.Include(m => m.MedicoEspecialidades).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return entity is null ? NotFound() : Ok(entity);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Medico medico)
        {
            _db.Medicos.Add(medico);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = medico.Id }, medico);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] Medico medico)
        {
            if (id != medico.Id) return BadRequest();
            _db.Entry(medico).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Medicos.FindAsync(id);
            if (entity is null) return NotFound();
            _db.Medicos.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
