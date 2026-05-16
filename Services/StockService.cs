using System;
using tsts_22_commerce.Data;
using tsts_22_commerce.Models;

namespace tsts_22_commerce.Services
{
    /// <summary>
    /// Сервис учёта товаров — принцип SRP.
    /// Отвечает только за бизнес-логику регистрации движений и консистентности остатков.
    /// </summary>
    public class StockService : IStockService
    {
        private readonly ProductRepository _productRepo;
        private readonly IRepository<StockMovement> _movementRepo;

        public StockService(ProductRepository productRepo, IRepository<StockMovement> movementRepo)
        {
            _productRepo = productRepo ?? throw new ArgumentNullException(nameof(productRepo));
            _movementRepo = movementRepo ?? throw new ArgumentNullException(nameof(movementRepo));
        }

        public void RegisterIncoming(int productId, int quantity, string comment, int? userId = null)
        {
            if (quantity <= 0) throw new ArgumentException("Количество должно быть больше 0", nameof(quantity));

            var product = _productRepo.GetById(productId)
                ?? throw new InvalidOperationException($"Товар с ID={productId} не найден");

            // Обновляем остаток
            product.Quantity += quantity;
            product.UpdatedAt = DateTime.Now;
            _productRepo.Update(product);

            // Фиксируем движение
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.In,
                Quantity = quantity,
                Comment = comment,
                Date = DateTime.Now,
                UserId = userId
            };
            _movementRepo.Add(movement);
            _movementRepo.Save();
        }

        public void RegisterOutgoing(int productId, int quantity, string comment, int? userId = null)
        {
            if (quantity <= 0) throw new ArgumentException("Количество должно быть больше 0", nameof(quantity));

            var product = _productRepo.GetById(productId)
                ?? throw new InvalidOperationException($"Товар с ID={productId} не найден");

            if (product.Quantity < quantity)
                throw new InvalidOperationException(
                    $"Недостаточно товара на складе. Доступно: {product.Quantity} шт., запрошено: {quantity} шт.");

            // Обновляем остаток
            product.Quantity -= quantity;
            product.UpdatedAt = DateTime.Now;
            _productRepo.Update(product);

            // Фиксируем движение
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.Out,
                Quantity = quantity,
                Comment = comment,
                Date = DateTime.Now,
                UserId = userId
            };
            _movementRepo.Add(movement);
            _movementRepo.Save();
        }
    }
}
