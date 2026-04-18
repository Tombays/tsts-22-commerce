using System.Windows;

namespace tsts_22_commerce.views { 
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeSampleData();
        }

        private void InitializeSampleData()
        {
            ProductNameValue.Text = "Ноутбук ASUS VivoBook";
            ProductQuantityValue.Text = "15 шт.";
            ProductArticleValue.Text = "NB-2024-001";
            ProductPriceValue.Text = "45 000 ₽";
            
            var historyData = new System.Collections.ObjectModel.ObservableCollection<HistoryItem>
            {
                new HistoryItem { Date = "18.04.2026", Operation = "Приход", Quantity = 10, Comment = "Поступление от поставщика" },
                new HistoryItem { Date = "17.04.2026", Operation = "Расход", Quantity = 3, Comment = "Продажа" },
                new HistoryItem { Date = "15.04.2026", Operation = "Приход", Quantity = 5, Comment = "Возврат от клиента" },
                new HistoryItem { Date = "10.04.2026", Operation = "Расход", Quantity = 7, Comment = "Продажа" }
            };

            HistoryDataGrid.ItemsSource = historyData;
        }
    }
    
    public class HistoryItem
    {
        public string Date { get; set; }
        public string Operation { get; set; }
        public int Quantity { get; set; }
        public string Comment { get; set; }
    }
}
