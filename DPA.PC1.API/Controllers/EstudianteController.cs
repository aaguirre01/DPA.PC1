using DPA.PC1.CORE.Core.Entities;
using DPA.PC1.CORE.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DPA.PC1.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudianteController : ControllerBase
    {
        private readonly UniversidadDbContext _context;
        public EstudianteController(UniversidadDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetEstudiantes()
        {
            var estudiantes = await _context.Estudiante.ToListAsync();
            return Ok(estudiantes);
        }
        [HttpPost]
        public async Task<IActionResult> CreateEstudiante([FromBody] Estudiante estudiante)
        {
            _context.Estudiante.Add(estudiante);
            await _context.SaveChangesAsync();
            return Ok(estudiante);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEstudiante(int id, [FromBody] Estudiante estudiante)
        {
            if (id != estudiante.Id)
                return BadRequest("El ID de la URL no coincide con el del cuerpo.");
            _context.Entry(estudiante).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(estudiante);

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEstudiante(int id)
        {
            var estudiante = await _context.Estudiante.FindAsync(id);
            if (estudiante == null)
            {
                return NotFound();
            }
            _context.Estudiante.Remove(estudiante);
            await _context.SaveChangesAsync();
            return Ok();
        }


    }
}
