using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication14.Models.Concrestes;
using WebApplication14.Models.ViewModels;
using WebApplication14.Repositories.Abstracts;

namespace WebApplication14.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        public readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productRepository.GetAllAsync();
            return Ok(products);
        }
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddProductVM product)
        {
            var newProduct = new Product
            {
                Name = product.Name,
                Description = product.Description
            };
            await _productRepository.AddAsync(newProduct);
            await _productRepository.SaveChangeAsync();
            return Ok(newProduct);
        }
        [HttpPut]
        public async Task<IActionResult> Update(int id, [FromBody] AddProductVM product)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return NotFound();
            }
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            await _productRepository.UpdateAsync(existingProduct);
            await _productRepository.SaveChangeAsync();
            return Ok(existingProduct);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var existingProduct = await _productRepository.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return NotFound();
            }
            await _productRepository.DeleteAsync(id);
            await _productRepository.SaveChangeAsync();
            return Ok(existingProduct);
        }
    }
}
