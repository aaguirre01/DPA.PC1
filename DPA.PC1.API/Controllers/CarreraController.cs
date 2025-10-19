using DPA.PC1.CORE.Core.Entities;
using DPA.PC1.CORE.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DPA.PC1.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarreraController : ControllerBase
    {
        private readonly UniversidadDbContext _context;
        public CarreraController(UniversidadDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetCarrera()
        {
            var carrera = await _context.Carrera.ToListAsync();
            return Ok(carrera);
        }
        [HttpPost]
        public async Task<IActionResult> CreateCarrera([FromBody] Carrera carrera)
        {
            _context.Carrera.Add(carrera);
            await _context.SaveChangesAsync();
            return Ok(carrera);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCarrera(int id, [FromBody] Carrera carrera)
        {
            if (id != carrera.Id)
                return BadRequest("El ID de la URL no coincide con el del cuerpo.");

            _context.Entry(carrera).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(carrera);
        
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCarrera(int id)
        {
            var carrera = await _context.Carrera.FindAsync(id);
            if (carrera == null)
            {
                return NotFound();
            }
            _context.Carrera.Remove(carrera);
            await _context.SaveChangesAsync();
            return Ok();
        }




    }


}
