using tsts_22_commerce.Models;

namespace tsts_22_commerce.ViewModels
{
    /// <summary>
    /// ViewModel для листового узла товара в TreeView.
    /// </summary>
    public class ProductViewModel : ViewModelBase
    {
        public Product Product { get; }
        public string Name => Product.Name;
        public int ProductId => Product.Id;

        public ProductViewModel(Product product)
        {
            Product = product;
        }
    }
}
