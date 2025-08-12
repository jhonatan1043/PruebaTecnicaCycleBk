using Domain.Dto;
using Domain.Entities;

namespace Domain.Interfaces.IRepositories
{
    public interface IProductRepository
    {
        Task<Product> Create(Product product);
        Task<List<Product>> GetAll();
        Task<Product?> GetById(int id);
        Task<bool> Update(Product product);
        Task<bool> Delete(Product product);

    }
}
