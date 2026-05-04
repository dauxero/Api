using ApiMuebles.Application.Interfaces;
using ApiMuebles.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiMuebles.Application.Repositories
{
    public class InMemoryFurnitureRepository : IFurnitureRepository
    {
        private static List<Furniture> _furnitures = new List<Furniture>();
        private static int _nextId = 1;

        public InMemoryFurnitureRepository()
        {
            if (!_furnitures.Any())
            {
                _furnitures.Add(new Furniture
                {
                    Id = _nextId++,
                    Name = "Silla de Comedor",
                    Material = "Madera",
                    Price = 45.99m,
                    Color = "Nogal",
                    IsAvailable = true,
                    CreatedAt = DateTime.Now
                });

                _furnitures.Add(new Furniture
                {
                    Id = _nextId++,
                    Name = "Mesa de Centro",
                    Material = "Vidrio y Acero",
                    Price = 120.50m,
                    Color = "Transparente",
                    IsAvailable = true,
                    CreatedAt = DateTime.Now
                });
            }
        }

        public Task<IEnumerable<Furniture>> GetAllAsync()
        {
            return Task.FromResult(_furnitures.AsEnumerable());
        }

        public Task<Furniture?> GetByIdAsync(int id)
        {
            var furniture = _furnitures.FirstOrDefault(f => f.Id == id);
            return Task.FromResult(furniture);
        }

        public Task<Furniture> AddAsync(Furniture furniture)
        {
            furniture.Id = _nextId++;
            _furnitures.Add(furniture);
            return Task.FromResult(furniture);
        }

        public Task UpdateAsync(Furniture furniture)
        {
            var index = _furnitures.FindIndex(f => f.Id == furniture.Id);
            if (index != -1)
            {
                _furnitures[index] = furniture;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var furniture = _furnitures.FirstOrDefault(f => f.Id == id);
            if (furniture != null)
            {
                _furnitures.Remove(furniture);
            }
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(int id)
        {
            var exists = _furnitures.Any(f => f.Id == id);
            return Task.FromResult(exists);
        }
    }
}
