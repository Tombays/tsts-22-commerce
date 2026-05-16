using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using tsts_22_commerce.Models;

namespace tsts_22_commerce.Data
{
    /// <summary>
    /// Специализированный репозиторий для Product — принцип OCP (Open/Closed).
    /// Расширяет базовый репозиторий без изменения его кода.
    /// </summary>
    public class ProductRepository : Repository<Product>
    {
        public ProductRepository(InventoryDbContext context) : base(context) { }

        /// <summary>
        /// Загружает все продукты вместе с категориями и движениями (eager loading).
        /// </summary>
        public IEnumerable<Product> GetAllWithDetails()
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Movements)
                .ToList();
        }

        /// <summary>
        /// Загружает продукт со всей историей движений.
        /// </summary>
        public Product GetWithMovements(int id)
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Movements.Select(m => m.User))
                .FirstOrDefault(p => p.Id == id);
        }

        /// <summary>
        /// Проверяет уникальность SKU (исключая текущий продукт при редактировании).
        /// </summary>
        public bool IsSkuUnique(string sku, int excludeProductId = 0)
        {
            return !_context.Products.Any(p => p.SKU == sku && p.Id != excludeProductId);
        }
    }
}
