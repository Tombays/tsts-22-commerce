using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using tsts_22_commerce.Commands;
using tsts_22_commerce.Data;
using tsts_22_commerce.Models;
using tsts_22_commerce.Services;

namespace tsts_22_commerce.ViewModels
{
    /// <summary>
    /// ViewModel главного окна — принципы SRP, OCP, DIP.
    /// Координирует взаимодействие между UI и сервисным слоем.
    /// </summary>
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly CategoryRepository  _categoryRepo;
        private readonly ProductRepository   _productRepo;
        private readonly IRepository<StockMovement> _movementRepo;
        private readonly IStockService       _stockService;
        private readonly ValidationService   _validationService;

        private ObservableCollection<CategoryViewModel> _categories;
        private Product   _selectedProduct;
        private string    _statusMessage;

        // Поля формы движения
        private bool   _isIncoming = true;
        private int    _movementQuantity = 1;
        private string _movementComment  = string.Empty;

        public ObservableCollection<CategoryViewModel> Categories
        {
            get => _categories;
            private set => SetProperty(ref _categories, value);
        }

        public Product SelectedProduct
        {
            get => _selectedProduct;
            set
            {
                if (SetProperty(ref _selectedProduct, value))
                {
                    OnPropertyChanged(nameof(ProductName));
                    OnPropertyChanged(nameof(ProductSku));
                    OnPropertyChanged(nameof(ProductQuantity));
                    OnPropertyChanged(nameof(ProductCategory));
                    LoadMovements();
                }
            }
        }

        // Вычисляемые свойства для биндинга карточки товара
        public string ProductName     => _selectedProduct?.Name     ?? "Выберите товар";
        public string ProductSku      => _selectedProduct?.SKU       ?? "—";
        public string ProductQuantity => _selectedProduct != null ? $"{_selectedProduct.Quantity} шт." : "0 шт.";
        public string ProductCategory => _selectedProduct?.Category?.Name ?? "—";

        public ObservableCollection<StockMovement> Movements { get; }
            = new ObservableCollection<StockMovement>();

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        // Форма движения товара
        public bool IsIncoming
        {
            get => _isIncoming;
            set => SetProperty(ref _isIncoming, value);
        }

        public int MovementQuantity
        {
            get => _movementQuantity;
            set => SetProperty(ref _movementQuantity, value);
        }

        public string MovementComment
        {
            get => _movementComment;
            set => SetProperty(ref _movementComment, value);
        }

        public ICommand RegisterMovementCommand { get; }
        public ICommand RefreshCommand          { get; }
        public MainWindowViewModel()
        {
            var context = new InventoryDbContext();

            _categoryRepo      = new CategoryRepository(context);
            _productRepo       = new ProductRepository(context);
            _movementRepo      = new Repository<StockMovement>(context);
            _stockService      = new StockService(_productRepo, _movementRepo);
            _validationService = new ValidationService();

            Categories = new ObservableCollection<CategoryViewModel>();

            RegisterMovementCommand = new RelayCommand(ExecuteRegisterMovement, CanRegisterMovement);
            RefreshCommand          = new RelayCommand(LoadData);

            LoadData();
        }
        
        private void LoadData()
        {
            try
            {
                var categories = _categoryRepo.GetAllWithProducts();
                Categories.Clear();
                foreach (var cat in categories)
                    Categories.Add(new CategoryViewModel(cat));

                StatusMessage = $"Загружено категорий: {Categories.Count}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки: {ex.Message}";
            }
        }

        private void LoadMovements()
        {
            Movements.Clear();
            if (_selectedProduct == null) return;

            try
            {
                // Перечитываем свежие данные из БД
                var fresh = _productRepo.GetWithMovements(_selectedProduct.Id);
                if (fresh == null) return;

                // Обновляем отображаемый остаток
                _selectedProduct.Quantity = fresh.Quantity;
                OnPropertyChanged(nameof(ProductQuantity));

                foreach (var m in fresh.Movements.OrderByDescending(m => m.Date))
                    Movements.Add(m);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка загрузки истории: {ex.Message}";
            }
        }

        private bool CanRegisterMovement(object _) => _selectedProduct != null && _movementQuantity > 0;

        private void ExecuteRegisterMovement(object _)
        {
            if (_selectedProduct == null) return;

            try
            {
                if (_isIncoming)
                    _stockService.RegisterIncoming(_selectedProduct.Id, _movementQuantity, _movementComment);
                else
                    _stockService.RegisterOutgoing(_selectedProduct.Id, _movementQuantity, _movementComment);

                // Сбрасываем форму
                MovementComment  = string.Empty;
                MovementQuantity = 1;

                StatusMessage = $"Операция зарегистрирована: {(_isIncoming ? "Приход" : "Расход")} {_movementQuantity} шт.";

                // Обновляем историю и дерево
                LoadMovements();
                RefreshTreeForProduct();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка операции", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
            }
        }

        /// <summary>
        /// Обновляет Quantity в ProductViewModel в дереве (без полной перезагрузки).
        /// </summary>
        private void RefreshTreeForProduct()
        {
            if (_selectedProduct == null) return;
            foreach (var catVm in Categories)
            {
                var pvm = catVm.Products.FirstOrDefault(p => p.ProductId == _selectedProduct.Id);
                if (pvm != null)
                {
                    // Перечитываем свежие данные
                    var fresh = _productRepo.GetById(_selectedProduct.Id);
                    if (fresh != null) _selectedProduct.Quantity = fresh.Quantity;
                    OnPropertyChanged(nameof(ProductQuantity));
                    break;
                }
            }
        }
    }
}
