using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using tsts_22_commerce.Models;

namespace tsts_22_commerce.Data
{
    public class CategoryRepository : Repository<Category>
    {
        public CategoryRepository(InventoryDbContext context) : base(context) { }

        /// <summary>
        /// Загружает все категории с продуктами.
        /// </summary>
        public IEnumerable<Category> GetAllWithProducts()
        {
            return _context.Categories
                .Include(c => c.Products)
                .ToList();
        }
    }
}
