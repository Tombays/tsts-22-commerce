using tsts_22_commerce.Models;

namespace tsts_22_commerce.Services
{
    /// <summary>
    /// Интерфейс сервиса учёта — принцип DIP (Dependency Inversion).
    /// </summary>
    public interface IStockService
    {
        /// <summary>Регистрирует приход товара и обновляет остаток.</summary>
        void RegisterIncoming(int productId, int quantity, string comment, int? userId = null);

        /// <summary>Регистрирует расход товара. Выбрасывает исключение при нехватке.</summary>
        void RegisterOutgoing(int productId, int quantity, string comment, int? userId = null);
    }
}
