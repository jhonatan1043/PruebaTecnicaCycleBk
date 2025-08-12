using Dapper;
using Domain.Entities;
using Domain.Interfaces.IRepositories;
using Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        private readonly string _connectionString;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
            _connectionString = _context.Database.GetDbConnection().ConnectionString;
        }

        public async Task<Product> Create(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> Delete(Product product)
        {
            product.Estado = false;
            _context.Products.Update(product);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<List<Product>> GetAll()
        {
            using var connection = new SqlConnection(_connectionString);
            const string sql = "Exec SP_LIST_PRODUCT";
            var products = await connection.QueryAsync<Product>(sql);
            return products.ToList();
        }

        public async Task<Product?> GetById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = $"Exec SP_LIST_PRODUCT_ID {id}";
            return await connection.QueryFirstOrDefaultAsync<Product>(sql);
        }

        public async Task<bool> Update(Product product)
        {
            _context.Products.Update(product);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
