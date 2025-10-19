using DPA.PC1.CORE.Core.Entities;
using DPA.PC1.CORE.Core.Interfaces;
using DPA.PC1.CORE.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPA.PC1.CORE.Infrastructure.Repositories
{
    public class EstudianteRepository : IEstudianteRepository
    {
        private readonly UniversidadDbContext _context;

        public EstudianteRepository(UniversidadDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Estudiante>> GetAllEstudiantesAsync()
        {
            return await _context.Estudiante.ToListAsync();
        }

        public async Task<Estudiante?> GetEstudianteByIdAsync(int id)
        {
            return await _context.Estudiante.FindAsync(id);
        }

        public async Task CreateEstudianteAsync(Estudiante estudiante)
        {
            await _context.Estudiante.AddAsync(estudiante);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEstudianteAsync(Estudiante estudiante)
        {
            _context.Entry(estudiante).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteEstudianteAsync(int id)
        {
            var estudiante = await GetEstudianteByIdAsync(id);
            if (estudiante != null)
            {
                _context.Estudiante.Remove(estudiante);
                await _context.SaveChangesAsync();
            }
        }


    }
}
