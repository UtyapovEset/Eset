using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToyStore.Models;

namespace ToyStore.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Roles.Any()) return;

            var roles = new List<Role>
            {
                new Role { Name = "Администратор" },
                new Role { Name = "Менеджер" },
                new Role { Name = "Авторизированный клиент" }
            };
            context.Roles.AddRange(roles);
            context.SaveChanges();

            var adminRole = context.Roles.First(r => r.Name == "Администратор");
            var managerRole = context.Roles.First(r => r.Name == "Менеджер");
            var clientRole = context.Roles.First(r => r.Name == "Авторизированный клиент");

            var users = new List<User>
            {
                new User { RoleId = adminRole.Id, FullName = "Ворсин Петр Евгеньевич", Login = "94d5ous@gmail.com", Password = "uzWC67" },
                new User { RoleId = adminRole.Id, FullName = "Старикова Елена Павловна", Login = "uth4iz@mail.com", Password = "2L6KZG" },
                new User { RoleId = adminRole.Id, FullName = "Одинцов Серафим Артёмович", Login = "yzls62@outlook.com", Password = "JlFRCZ" },
                new User { RoleId = managerRole.Id, FullName = "Михайлюк Анна Вячеславовна", Login = "1diph5e@tutanota.com", Password = "8ntwUp" },
                new User { RoleId = managerRole.Id, FullName = "Ситдикова Елена Анатольевна", Login = "tjde7c@yahoo.com", Password = "YOyhfR" },
                new User { RoleId = managerRole.Id, FullName = "Никифорова Весения Николаевна", Login = "wpmrc3do@tutanota.com", Password = "RSbvHv" },
                new User { RoleId = clientRole.Id, FullName = "Степанов Михаил Артёмович", Login = "5d4zbu@tutanota.com", Password = "rwVDh9" },
                new User { RoleId = clientRole.Id, FullName = "Ворсин Петр Евгеньевич", Login = "ptec8ym@yahoo.com", Password = "LdNyos" },
                new User { RoleId = clientRole.Id, FullName = "Старикова Елена Павловна", Login = "1qz4kw@mail.com", Password = "gynQMT" },
                new User { RoleId = clientRole.Id, FullName = "Сазонов Руслан Германович", Login = "4np6se@mail.com", Password = "AtnDjr" }
            };
            context.Users.AddRange(users);

            var suppliers = new List<Supplier>
            {
                new Supplier { Name = "Pikeshop" },
                new Supplier { Name = "Playbig" },
                new Supplier { Name = "Knauf" },
                new Supplier { Name = "CHILITOY" },
                new Supplier { Name = "Vinylon" }
            };
            context.Suppliers.AddRange(suppliers);

            var manufacturers = new List<Manufacturer>
            {
                new Manufacturer { Name = "ABSпластик" },
                new Manufacturer { Name = "BambiniFelici" },
                new Manufacturer { Name = "Junion" }
            };
            context.Manufacturers.AddRange(manufacturers);

            var categories = new List<Category>
            {
                new Category { Name = "Игровой набор" },
                new Category { Name = "Конструктор" },
                new Category { Name = "Детский музыкальный инструмент" },
                new Category { Name = "Машинка" }
            };
            context.Categories.AddRange(categories);

            context.SaveChanges();

            var products = new List<Product>
            {
                new Product { Article = "PMEZMH", Name = "Детский игровой набор машинок Щенячий патруль / Dogs mini . 9 героев + 9 инерфионных машинок", Unit = "шт.", Price = 1414, SupplierId = 1, ManufacturerId = 1, CategoryId = 1, Discount = 22, StockQuantity = 50, Description = "Детский набор машинок с героями мультсериала «Щенячий патруль»...", Photo = "1.jpg" },
                new Product { Article = "BPV4MM", Name = "Конструктор Гарри Поттер Сова Букля 630 деталей совместим с lego harry potter, лего совместимый)", Unit = "шт.", Price = 771, SupplierId = 2, ManufacturerId = 1, CategoryId = 2, Discount = 15, StockQuantity = 26, Description = "Коллекционная модель Букля состоит из множества потрясающих элементов...", Photo = "2.jpg" },
                new Product { Article = "JVL42J", Name = "Музыкальные инструменты для детей, ксилофон, барабаны, развивающие игрушки, игрушки для детей", Unit = "шт.", Price = 2750, SupplierId = 2, ManufacturerId = 2, CategoryId = 3, Discount = 15, StockQuantity = 0, Description = "Откройте мир музыки для вашего ребенка...", Photo = "3.jpg" },
                new Product { Article = "F895RB", Name = "Машинка игрушка диско шар светящаяся музыкальная", Unit = "шт.", Price = 368, SupplierId = 3, ManufacturerId = 1, CategoryId = 4, Discount = 6, StockQuantity = 7, Description = "Светящаяся музыкальная машина с диско шаром...", Photo = "4.jpg" },
                new Product { Article = "3XBOTN", Name = "Игровой набор Hot Wheels Action Loop Cyclone Challenge Track, с машинкой и удобным хранением, HTK16", Unit = "шт.", Price = 3426, SupplierId = 3, ManufacturerId = 2, CategoryId = 1, Discount = 10, StockQuantity = 21, Description = "Игровой набор Hot Wheels Action Loop Cyclone Challenge Track...", Photo = "5.jpg" },
                new Product { Article = "3L7RCZ", Name = "Игровой набор с деревянными машинками Стройплощадка Кран-Паркс, Junion", Unit = "шт.", Price = 7400, SupplierId = 3, ManufacturerId = 3, CategoryId = 1, Discount = 15, StockQuantity = 0, Description = "Игровой набор «Стройплощадка Кран-Паркс Junion»...", Photo = "6.jpg" },
                new Product { Article = "S72AM3", Name = "Синтезатор детский с микрофоном 61 клавиша", Unit = "шт.", Price = 1749, SupplierId = 4, ManufacturerId = 3, CategoryId = 3, Discount = 10, StockQuantity = 35, Description = "Откройте для ребенка дверь в мир музыки...", Photo = "7.jpg" },
                new Product { Article = "2G3280", Name = "Деревянный игровой набор JUNION Стройплощадка \"Кран-Паркс\" с подъёмным, строительным краном и машинками, 18 предметов, подвижные элементы", Unit = "шт.", Price = 1624, SupplierId = 5, ManufacturerId = 3, CategoryId = 1, Discount = 9, StockQuantity = 20, Description = "Игровой набор «Стройплощадка Кран-Паркс Junion»...", Photo = "8.jpg" },
                new Product { Article = "MIO8YV", Name = "Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей", Unit = "шт.", Price = 305, SupplierId = 5, ManufacturerId = 2, CategoryId = 3, Discount = 9, StockQuantity = 31, Description = "Музыкальная игрушка интерактивная Пульт...", Photo = "9.jpg" },
                new Product { Article = "UER2QD", Name = "Большой набор опытов и экспериментов для детей 14 в 1", Unit = "шт.", Price = 2506, SupplierId = 5, ManufacturerId = 2, CategoryId = 1, Discount = 8, StockQuantity = 27, Description = "Большой набор опытов и экспериментов для детей 14 в 1", Photo = "10.jpg" }
            };
            context.Products.AddRange(products);

            var pickupPoints = new List<PickupPoint>
            {
                new PickupPoint { Address = "420151, г. Лесной, ул. Вишневая, 32" },
                new PickupPoint { Address = "125061, г. Лесной, ул. Подгорная, 8" },
                new PickupPoint { Address = "630370, г. Лесной, ул. Шоссейная, 24" },
                new PickupPoint { Address = "400562, г. Лесной, ул. Зеленая, 32" },
                new PickupPoint { Address = "614510, г. Лесной, ул. Маяковского, 47" },
                new PickupPoint { Address = "410542, г. Лесной, ул. Светлая, 46" },
                new PickupPoint { Address = "620839, г. Лесной, ул. Цветочная, 8" },
                new PickupPoint { Address = "443890, г. Лесной, ул. Коммунистическая, 1" },
                new PickupPoint { Address = "603379, г. Лесной, ул. Спортивная, 46" },
                new PickupPoint { Address = "603721, г. Лесной, ул. Гоголя, 41" },
                new PickupPoint { Address = "410172, г. Лесной, ул. Северная, 13" },
                new PickupPoint { Address = "614611, г. Лесной, ул. Молодежная, 50" },
                new PickupPoint { Address = "454311, г.Лесной, ул. Новая, 19" },
                new PickupPoint { Address = "660007, г.Лесной, ул. Октябрьская, 19" },
                new PickupPoint { Address = "603036, г. Лесной, ул. Садовая, 4" },
                new PickupPoint { Address = "394060, г.Лесной, ул. Фрунзе, 43" },
                new PickupPoint { Address = "410661, г. Лесной, ул. Школьная, 50" },
                new PickupPoint { Address = "625590, г. Лесной, ул. Коммунистическая, 20" },
                new PickupPoint { Address = "625683, г. Лесной, ул. 8 Марта" },
                new PickupPoint { Address = "450983, г.Лесной, ул. Комсомольская, 26" }
            };
            context.PickupPoints.AddRange(pickupPoints);

            context.SaveChanges();

            var client1 = context.Users.First(u => u.Login == "5d4zbu@tutanota.com");
            var client2 = context.Users.First(u => u.Login == "ptec8ym@yahoo.com");
            var client3 = context.Users.First(u => u.Login == "1qz4kw@mail.com");
            var client4 = context.Users.First(u => u.Login == "4np6se@mail.com");

            var order1 = new Order
            {
                OrderNumber = 1,
                OrderDate = new DateTime(2025, 2, 27),
                DeliveryDate = new DateTime(2025, 4, 20),
                PickupPointId = 1,
                ClientId = client1.Id,
                PickupCode = 901,
                Status = "Завершен"
            };
            context.Orders.Add(order1);
            context.SaveChanges();

            context.OrderItems.AddRange(new List<OrderItem>
            {
                new OrderItem { OrderId = order1.Id, ProductArticle = "PMEZMH", Quantity = 2 },
                new OrderItem { OrderId = order1.Id, ProductArticle = "BPV4MM", Quantity = 2 }
            });

            var order2 = new Order
            {
                OrderNumber = 2,
                OrderDate = new DateTime(2024, 9, 28),
                DeliveryDate = new DateTime(2025, 4, 21),
                PickupPointId = 11,
                ClientId = client2.Id,
                PickupCode = 902,
                Status = "Завершен"
            };
            context.Orders.Add(order2);
            context.SaveChanges();

            context.OrderItems.AddRange(new List<OrderItem>
            {
                new OrderItem { OrderId = order2.Id, ProductArticle = "JVL42J", Quantity = 1 },
                new OrderItem { OrderId = order2.Id, ProductArticle = "F895RB", Quantity = 1 }
            });

            var order3 = new Order
            {
                OrderNumber = 3,
                OrderDate = new DateTime(2025, 3, 21),
                DeliveryDate = new DateTime(2025, 4, 22),
                PickupPointId = 2,
                ClientId = client3.Id,
                PickupCode = 903,
                Status = "Завершен"
            };
            context.Orders.Add(order3);
            context.SaveChanges();

            context.OrderItems.AddRange(new List<OrderItem>
            {
                new OrderItem { OrderId = order3.Id, ProductArticle = "3XBOTN", Quantity = 10 },
                new OrderItem { OrderId = order3.Id, ProductArticle = "3L7RCZ", Quantity = 10 }
            });

            var order4 = new Order
            {
                OrderNumber = 4,
                OrderDate = new DateTime(2025, 2, 20),
                DeliveryDate = new DateTime(2025, 4, 23),
                PickupPointId = 11,
                ClientId = client4.Id,
                PickupCode = 904,
                Status = "Завершен"
            };
            context.Orders.Add(order4);
            context.SaveChanges();

            context.OrderItems.AddRange(new List<OrderItem>
            {
                new OrderItem { OrderId = order4.Id, ProductArticle = "S72AM3", Quantity = 5 },
                new OrderItem { OrderId = order4.Id, ProductArticle = "2G3280", Quantity = 4 }
            });

            var order5 = new Order
            {
                OrderNumber = 5,
                OrderDate = new DateTime(2025, 3, 17),
                DeliveryDate = new DateTime(2025, 4, 24),
                PickupPointId = 2,
                ClientId = client1.Id,
                PickupCode = 905,
                Status = "Завершен"
            };
            context.Orders.Add(order5);
            context.SaveChanges();

            context.OrderItems.AddRange(new List<OrderItem>
            {
                new OrderItem { OrderId = order5.Id, ProductArticle = "MIO8YV", Quantity = 2 },
                new OrderItem { OrderId = order5.Id, ProductArticle = "UER2QD", Quantity = 2 }
            });

            var order8 = new Order
            {
                OrderNumber = 8,
                OrderDate = new DateTime(2025, 3, 31),
                DeliveryDate = new DateTime(2025, 4, 27),
                PickupPointId = 19,
                ClientId = client4.Id,
                PickupCode = 908,
                Status = "Новый"
            };
            context.Orders.Add(order8);
            context.SaveChanges();

            context.OrderItems.AddRange(new List<OrderItem>
            {
                new OrderItem { OrderId = order8.Id, ProductArticle = "3XBOTN", Quantity = 10 },
                new OrderItem { OrderId = order8.Id, ProductArticle = "3L7RCZ", Quantity = 10 }
            });

            var order9 = new Order
            {
                OrderNumber = 9,
                OrderDate = new DateTime(2025, 4, 2),
                DeliveryDate = new DateTime(2025, 4, 28),
                PickupPointId = 5,
                ClientId = client3.Id,
                PickupCode = 909,
                Status = "Новый"
            };
            context.Orders.Add(order9);
            context.SaveChanges();

            context.OrderItems.AddRange(new List<OrderItem>
            {
                new OrderItem { OrderId = order9.Id, ProductArticle = "S72AM3", Quantity = 5 },
                new OrderItem { OrderId = order9.Id, ProductArticle = "2G3280", Quantity = 4 }
            });

            context.SaveChanges();
        }
    }
}
