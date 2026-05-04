namespace ApiMuebles.Application.Dtos
{
    public class CreateFurnitureDto
    {
        public string Name { get; set; } = string.Empty;
        public string Material { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Color { get; set; } = string.Empty;
    }
}
