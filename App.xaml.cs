using System;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Windows;
using tsts_22_commerce.Data;
using tsts_22_commerce.Migrations;

namespace tsts_22_commerce
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Автоматически создаём / мигрируем БД и заполняем начальными данными
                Database.SetInitializer(
                    new MigrateDatabaseToLatestVersion<InventoryDbContext, Configuration>());

                using (var ctx = new InventoryDbContext())
                    ctx.Database.Initialize(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка инициализации базы данных:\n{ex.Message}",
                    "Ошибка запуска",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown(1);
            }
        }
    }
}
