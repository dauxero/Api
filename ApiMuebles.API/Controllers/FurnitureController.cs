using Microsoft.AspNetCore.Mvc;
using ApiMuebles.Application.Dtos;
using ApiMuebles.Application.Interfaces;
using System.Threading.Tasks;

namespace ApiMuebles.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FurnitureController : ControllerBase
    {
        private readonly IFurnitureService _furnitureService;

        public FurnitureController(IFurnitureService furnitureService)
        {
            _furnitureService = furnitureService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFurnitures()
        {
            var furnitures = await _furnitureService.GetAllFurnituresAsync();
            return Ok(furnitures);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFurnitureById(int id)
        {
            var furniture = await _furnitureService.GetFurnitureByIdAsync(id);
            if (furniture == null)
                return NotFound();

            return Ok(furniture);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFurniture([FromBody] CreateFurnitureDto createFurnitureDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdFurniture = await _furnitureService.CreateFurnitureAsync(createFurnitureDto);
                return CreatedAtAction(nameof(GetFurnitureById), new { id = createdFurniture.Id }, createdFurniture);
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFurniture(int id, [FromBody] UpdateFurnitureDto updateFurnitureDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedFurniture = await _furnitureService.UpdateFurnitureAsync(id, updateFurnitureDto);
                if (updatedFurniture == null)
                    return NotFound();

                return Ok(updatedFurniture);
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFurniture(int id)
        {
            var deleted = await _furnitureService.DeleteFurnitureAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
