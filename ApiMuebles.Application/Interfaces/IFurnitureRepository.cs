using ApiMuebles.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiMuebles.Application.Interfaces
{
    public interface IFurnitureRepository
    {
        Task<IEnumerable<Furniture>> GetAllAsync();
        Task<Furniture?> GetByIdAsync(int id);
        Task<Furniture> AddAsync(Furniture furniture);
        Task UpdateAsync(Furniture furniture);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
