using EstoqueApi.Data;
using EstoqueApi.DTOs;
using EstoqueApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EstoqueApi.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var products = await _context.Products.Select(p => new ProductResponseDto
            {
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,

            }).ToListAsync();

            if (products == null || !products.Any())
            {
                throw new Exception("Nenhum produto encontrado.");
            }

            return products;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetByIdAsync(int id)
        {
            var products = await _context.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductResponseDto
                {
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                })
                .ToListAsync();
            
            return products;
        }

        public async Task<string> RegisterProductAsync(RegisterProductDto registerProductDto)
        {
            var product = new Product
            {
                Name = registerProductDto.Name,
                Description = registerProductDto.Description,
                Price = registerProductDto.Price,
                Stock = registerProductDto.Stock,
                CreationDate = DateTime.UtcNow
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return "Produto Cadastrado Com Sucesso!";
        }

        public async Task<string> UpdateProductAsync(int id, ProductUpdateDto productUpdateDto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new Exception("Produto não encontrado.");
            }

            if (productUpdateDto.Name != null) product.Name = productUpdateDto.Name;
            if (productUpdateDto.Description != null) product.Description = productUpdateDto.Description;
            if (productUpdateDto.Price.HasValue) product.Price = productUpdateDto.Price.Value;
            if (productUpdateDto.Stock.HasValue) product.Stock = productUpdateDto.Stock.Value;

            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return "Produto Atualizado Com Sucesso!";
        }
        public async Task<string> UpdateProductStockAsync(int id, int quantity)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new Exception("Produto não encontrado.");
            }
            if (product.Stock < quantity)
            {
                throw new Exception("Estoque insuficiente para a quantidade solicitada.");
            }

            product.Stock -= quantity;

            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return "Estoque do produto atualizado com sucesso!";
        }

        public async Task<IEnumerable<ProductResponseDto>> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new Exception("Produto não encontrado.");
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            var products = await _context.Products.Select(p => new ProductResponseDto
            {
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
            }).ToListAsync();
            return products;
        }
        public async Task<int> GetProductStockAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new Exception("Produto não encontrado.");
            }
            return product.Stock;
        }
    }
}
