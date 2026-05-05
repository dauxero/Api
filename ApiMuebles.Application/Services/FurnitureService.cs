using ApiMuebles.Application.Dtos;
using ApiMuebles.Application.Interfaces;
using ApiMuebles.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMuebles.Application.Services
{
    public class FurnitureService : IFurnitureService
    {
        private readonly IFurnitureRepository _repository;

        public FurnitureService(IFurnitureRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<FurnitureDto>> GetAllFurnituresAsync()
        {
            var furnitures = await _repository.GetAllAsync();
            return furnitures.Select(f => MapToDto(f));
        }

        public async Task<FurnitureDto?> GetFurnitureByIdAsync(int id)
        {
            var furniture = await _repository.GetByIdAsync(id);
            return furniture != null ? MapToDto(furniture) : null;
        }

        public async Task<FurnitureDto> CreateFurnitureAsync(CreateFurnitureDto createDto)
        {
            if (string.IsNullOrWhiteSpace(createDto.Name))
                throw new ArgumentException("Name is required");

            if (createDto.Price <= 0)
                throw new ArgumentException("Price must be greater than zero");

            var furniture = new Furniture
            {
                Name = createDto.Name,
                Material = createDto.Material,
                Price = createDto.Price,
                Color = createDto.Color,
                IsAvailable = true,
                CreatedAt = DateTime.Now
            };

            var createdFurniture = await _repository.AddAsync(furniture);
            return MapToDto(createdFurniture);
        }

        public async Task<FurnitureDto?> UpdateFurnitureAsync(int id, UpdateFurnitureDto updateDto)
        {
            var existingFurniture = await _repository.GetByIdAsync(id);
            if (existingFurniture == null)
                return null;

            existingFurniture.UpdateDetails(
                updateDto.Name,
                updateDto.Material,
                updateDto.Price,
                updateDto.Color
            );

            await _repository.UpdateAsync(existingFurniture);
            return MapToDto(existingFurniture);
        }

        public async Task<bool> DeleteFurnitureAsync(int id)
        {
            if (!await _repository.ExistsAsync(id))
                return false;

            await _repository.DeleteAsync(id);
            return true;
        }

        private FurnitureDto MapToDto(Furniture furniture)
        {
            return new FurnitureDto
            {
                Id = furniture.Id,
                Name = furniture.Name,
                Material = furniture.Material,
                Price = furniture.Price,
                Color = furniture.Color,
                IsAvailable = furniture.IsAvailable,
                CreatedAt = furniture.CreatedAt,
                UpdatedAt = furniture.UpdatedAt
            };
        }
    }
}
