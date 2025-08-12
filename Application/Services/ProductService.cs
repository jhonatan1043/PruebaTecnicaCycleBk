using Domain.Dto;
using Domain.Entities;
using Domain.Interfaces.IRepositories;
using Domain.Interfaces.IServices;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            this._productRepository = productRepository;
        }

        public async Task<Product> Create(ProductDto product)
        {
            Product prod = ConvertDto(product);
            return await _productRepository.Create(prod);
        }

        public Task<bool> Delete(Product product)
        {
           return _productRepository.Delete(product);
        }

        public async Task<List<Product>> GetAll()
        {
            return await _productRepository.GetAll();
        }

        public async Task<Product?> GetById(int id)
        {
            return await _productRepository.GetById(id);
        }

        public async Task<bool> Update(ProductDto product)
        {
            Product prod = ConvertDto(product);
            return await _productRepository.Update(prod);
        }

        private Product ConvertDto(ProductDto productDto)
        {
            Product prod = new Product()
            {
                Id = productDto.Id,
                Nombre = productDto.Nombre,
                Precio = productDto.Precio,
                Categoria = productDto.Categoria,
                Descripcion = productDto.Descripcion,
                Imagen = productDto.Imagen,
            };

            return prod;
        }
    }
}
