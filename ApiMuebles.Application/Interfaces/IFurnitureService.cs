using ApiMuebles.Application.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiMuebles.Application.Interfaces
{
    public interface IFurnitureService
    {
        Task<IEnumerable<FurnitureDto>> GetAllFurnituresAsync();
        Task<FurnitureDto?> GetFurnitureByIdAsync(int id);
        Task<FurnitureDto> CreateFurnitureAsync(CreateFurnitureDto createDto);
        Task<FurnitureDto?> UpdateFurnitureAsync(int id, UpdateFurnitureDto updateDto);
        Task<bool> DeleteFurnitureAsync(int id);
    }
}
