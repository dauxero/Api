using System;

namespace ApiMuebles.Domain.Entities
{
    public class Furniture
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Color { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public void UpdateDetails(string name, string material, decimal price, string color)
        {
            Name = name;
            Material = material;
            Price = price;
            Color = color;
            UpdatedAt = DateTime.Now;
        }
    }
}
