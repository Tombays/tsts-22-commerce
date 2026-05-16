using System.Collections.ObjectModel;
using tsts_22_commerce.Models;

namespace tsts_22_commerce.ViewModels
{
    /// <summary>
    /// ViewModel для узла категории в TreeView.
    /// </summary>
    public class CategoryViewModel : ViewModelBase
    {
        public Category Category { get; }
        public string Name => Category.Name;

        private ObservableCollection<ProductViewModel> _products;
        public ObservableCollection<ProductViewModel> Products
        {
            get => _products;
            set => SetProperty(ref _products, value);
        }

        public CategoryViewModel(Category category)
        {
            Category = category;
            _products = new ObservableCollection<ProductViewModel>();
            foreach (var p in category.Products)
                _products.Add(new ProductViewModel(p));
        }
    }
}
