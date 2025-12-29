using HatDinhDuong.API.Models;
using HatDinhDuong.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace HatDinhDuong.API.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductServices _service;

        public ProductsController(IProductServices service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            if (!result.Success)
                return StatusCode(500, result.Message);

            return Ok(result.Data);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (!result.Success)
                return NotFound(result.Message);

            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] products model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.CreateAsync(model);
            if (!result.Success)
                return StatusCode(500, result.Message);

            return CreatedAtAction(nameof(GetById), new { id = result.Data!.id }, result.Data);
        }
        [HttpPost]                      
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] products model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.UpdateAsync(id, model);
            if (!result.Success)
                return NotFound(result.Message);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            var result = await _service.SoftDeleteAsync(id, User?.Identity?.Name);
            if (!result.Success)
                return NotFound(result.Message);

            return NoContent();
        }
    }
}