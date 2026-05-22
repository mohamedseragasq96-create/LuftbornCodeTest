using LuftbornCodeTest.DTOs;
using LuftbornCodeTest.Models;

namespace LuftbornCodeTest.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(CreateProductDto createProductDto);
        Task<bool> UpdateAsync(int id,UpdateProductDto updateProductDto);
        Task<bool> DeleteAsync(int id);
    }
}
