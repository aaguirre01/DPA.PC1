using DPA.PC1.CORE.Core.Entities;

namespace DPA.PC1.CORE.Core.Interfaces
{
    public interface IEstudianteRepository
    {
        Task CreateEstudianteAsync(Estudiante estudiante);
        Task DeleteEstudianteAsync(int id);
        Task<IEnumerable<Estudiante>> GetAllEstudiantesAsync();
        Task<Estudiante?> GetEstudianteByIdAsync(int id);
        Task UpdateEstudianteAsync(Estudiante estudiante);
    }
}