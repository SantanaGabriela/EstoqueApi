using EstoqueApi.DTOs;
using EstoqueApi.Models;

namespace EstoqueApi.Services.Products
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllAsync();
        Task<IEnumerable<ProductResponseDto>> GetByIdAsync(int id);
        Task<IEnumerable<ProductResponseDto>> DeleteProductAsync(int id);
        Task<string> RegisterProductAsync(RegisterProductDto registerProductDto);  
        Task<string> UpdateProductAsync(int id, ProductUpdateDto productUpdateDto);
        Task<string> UpdateProductStockAsync(int id, int quantity);
        Task<int> GetProductStockAsync(int id);
    }
}
