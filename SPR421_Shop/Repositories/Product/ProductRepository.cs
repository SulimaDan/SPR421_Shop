using Microsoft.EntityFrameworkCore;
using SPR421_Shop.Models;
using SPR421_Shop_MVC.Models.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SPR421_Shop_MVC.Models.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ShopDbContext _context;

        public ProductRepository(ShopDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> Products => _context.Products.Include(p => p.Category);

        public Product GetById(int id)
        {
            return _context.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
        }

        public IEnumerable<Product> GetByCategory(int categoryId)
        {
            return _context.Products.Include(p => p.Category)
                                    .Where(p => p.CategoryId == categoryId)
                                    .ToList();
        }

        public IEnumerable<Product> GetByPrice(decimal minPrice, decimal maxPrice)
        {
            return _context.Products.Include(p => p.Category)
                                    .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
                                    .ToList();
        }

        public void Create(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void Update(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var product = GetById(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId)
        {
            return await _context.Products.Include(p => p.Category)
                                         .Where(p => p.CategoryId == categoryId)
                                         .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetByPriceAsync(decimal minPrice, decimal maxPrice)
        {
            return await _context.Products.Include(p => p.Category)
                                         .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
                                         .ToListAsync();
        }

        public async Task CreateAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await GetByIdAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}