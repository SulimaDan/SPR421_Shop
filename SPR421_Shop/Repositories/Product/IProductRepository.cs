using SPR421_Shop.Models;
using SPR421_Shop_MVC.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SPR421_Shop_MVC.Models.Interfaces
{
    public interface IProductRepository
    {
        IEnumerable<Product> Products { get; }

        Product GetById(int id);
        IEnumerable<Product> GetByCategory(int categoryId);
        IEnumerable<Product> GetByPrice(decimal minPrice, decimal maxPrice);
        void Create(Product product);
        void Update(Product product);
        void Delete(int id);

        Task<Product> GetByIdAsync(int id);
        Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<Product>> GetByPriceAsync(decimal minPrice, decimal maxPrice);
        Task CreateAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}