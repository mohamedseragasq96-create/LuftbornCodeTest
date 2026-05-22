using LuftbornCodeTest.DTOs;
using LuftbornCodeTest.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LuftbornCodeTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if(product == null) 
                return NotFound(new {message = "Product not found..."});

            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto createProductDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _productService.CreateAsync(createProductDto);
            return CreatedAtAction(nameof(GetById), new {id = product.Id}, product);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateProductDto updateProductDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            
            var isUpdated = await _productService.UpdateAsync(id, updateProductDto);
            if (!isUpdated)
                return NotFound(new { message = "Product not found..." });

            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _productService.DeleteAsync(id);
            if(!isDeleted)
                return NotFound(new { message = "Product not found..." });

            return NoContent();
        }
    }
}
