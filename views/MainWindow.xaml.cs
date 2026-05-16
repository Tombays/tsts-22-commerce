using System.Windows;
using System.Windows.Controls;
using tsts_22_commerce.ViewModels;

namespace tsts_22_commerce.views
{
    public partial class MainWindow : Window
    {
        private MainWindowViewModel ViewModel => DataContext as MainWindowViewModel;

        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обрабатывает выбор элемента в TreeView.
        /// Если выбран ProductViewModel — передаём модель в VM.
        /// Если выбрана CategoryViewModel — сбрасываем выбор.
        /// </summary>
        private void ProductTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (ViewModel == null) return;

            if (e.NewValue is ProductViewModel pvm)
                ViewModel.SelectedProduct = pvm.Product;
            else
                ViewModel.SelectedProduct = null;
        }
    }
}
