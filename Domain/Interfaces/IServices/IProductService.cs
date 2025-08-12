using Domain.Dto;
using Domain.Entities;

namespace Domain.Interfaces.IServices
{
    public interface IProductService
    {
        Task<Product> Create(ProductDto product);
        Task<List<Product>> GetAll();
        Task<Product?> GetById(int id);
        Task<bool> Update(ProductDto product);
        Task<bool> Delete(Product product);

    }
}
