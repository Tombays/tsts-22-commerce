namespace tsts_22_commerce.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    using tsts_22_commerce.Data;
    using tsts_22_commerce.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<InventoryDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
            ContextKey = "tsts_22_commerce.Data.InventoryDbContext";
        }

        protected override void Seed(InventoryDbContext context)
        {
            // Категории
            var electronics = context.Categories.Find(1) ?? new Category { Name = "Электроника" };
            var office      = context.Categories.Find(2) ?? new Category { Name = "Офис" };
            var furniture   = context.Categories.Find(3) ?? new Category { Name = "Мебель" };

            if (electronics.Id == 0) context.Categories.Add(electronics);
            if (office.Id == 0)      context.Categories.Add(office);
            if (furniture.Id == 0)   context.Categories.Add(furniture);
            context.SaveChanges();

            // Пользователи
            context.Users.AddOrUpdate(
                u => u.Name,
                new User { Name = "Администратор" },
                new User { Name = "Кладовщик" }
            );
            context.SaveChanges();

            // Продукты
            context.Products.AddOrUpdate(
                p => p.SKU,
                new Product { SKU = "NB-2024-001",    Name = "Ноутбук ASUS VivoBook",  Quantity = 15, CategoryId = electronics.Id },
                new Product { SKU = "MON-2024-001",   Name = "Монитор LG 27 дюймов",   Quantity = 8,  CategoryId = electronics.Id },
                new Product { SKU = "KB-2024-001",    Name = "Клавиатура Logitech K380",Quantity = 25, CategoryId = electronics.Id },
                new Product { SKU = "PAPER-2024-001", Name = "Бумага А4 Papel",         Quantity = 100,CategoryId = office.Id },
                new Product { SKU = "PEN-2024-001",   Name = "Ручка шариковая BIC",     Quantity = 500,CategoryId = office.Id },
                new Product { SKU = "DESK-2024-001",  Name = "Стол офисный 160x80",     Quantity = 5,  CategoryId = furniture.Id },
                new Product { SKU = "CHAIR-2024-001", Name = "Кресло руководителя",     Quantity = 10, CategoryId = furniture.Id }
            );
            context.SaveChanges();
        }
    }
}
