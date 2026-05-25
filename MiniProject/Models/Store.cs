using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json; 

namespace MiniProject.Models
{
    internal class Store
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public List<Order> Orders { get; set; } = new List<Order>();
        private readonly string _filePath = "database.txt";
        private readonly string _orderFilePath = "Orders.json";

        public void CreateProduct(string name, decimal price, byte stock)
        {
            if (price <= 0 || stock < 0)
            {
                Console.WriteLine("Xəta: Qiymət və ya stok düzgün deyil!");
                return;
            }

            Product p = new Product(name, price, stock);

            if (!string.IsNullOrEmpty(p.Name))
            {
                Products.Add(p);
                UpdateFile();
                Console.WriteLine("Məhsul uğurla yaradıldı.");
            }
            else
            {
                Console.WriteLine("Xəta: Bu adda məhsul artıq mövcuddur!");
            }
        }

        public void DeleteProduct(int id)
        {
            var product = Products.FirstOrDefault(x => x.Id == id);
            if (product != null)
            {
                Products.Remove(product);
                UpdateFile();
                Console.WriteLine("Məhsul silindi.");
            }
            else Console.WriteLine("Məhsul tapılmadı.");
        }

        public void GetProductById(int id)
        {
            var p = Products.FirstOrDefault(x => x.Id == id);
            if (p != null) p.PrintInfo();
            else Console.WriteLine("Məhsul tapılmadı.");
        }

        public void ShowAllProducts()
        {
            if (Products.Count == 0) { Console.WriteLine("Siyahı boşdur."); return; }

            foreach (var p in Products)
            {
                string status = p.Stock == 0 ? " - Out of Stock" : "";
                Console.WriteLine($"ID: {p.Id}, Ad: {p.Name}, Qiymət: {p.Price}, Stok: {p.Stock}{status}");
            }
        }
 
        public void RefillProduct(int id, int amount)
        {
            if (amount < 0) { Console.WriteLine("Xəta: Artım mənfi ola bilməz!"); return; }

            var p = Products.FirstOrDefault(x => x.Id == id);
            if (p != null)
            {
                p.Stock = (byte)(p.Stock + amount);
                UpdateFile();
                Console.WriteLine("Stok yeniləndi.");
            }
            else Console.WriteLine("Product not found. Əsas səhifəyə qayıdılır...");
        }

        public void OrderProduct()
        {
            Console.Write("Email daxil edin: ");
            string email = Console.ReadLine();

            if (string.IsNullOrEmpty(email) || !email.Contains("@"))
            {
                Console.WriteLine("Xəta: Email düzgün deyil!");
                return;
            }

            Order newOrder = new Order(email);
            bool isOrdering = true;

            while (isOrdering)
            {
                Console.Write("Məhsul ID-sini daxil edin (Bitirmək üçün 0): ");
                if (!int.TryParse(Console.ReadLine(), out int prodId) || prodId == 0) break;

                var product = Products.FirstOrDefault(p => p.Id == prodId);
                if (product == null)
                {
                    Console.WriteLine("Məhsul tapılmadı!");
                    continue;
                }

                Console.Write($"Neçə ədəd {product.Name} istəyirsiniz? (Stok: {product.Stock}): ");
                int count = int.Parse(Console.ReadLine());

                if (count > product.Stock)
                {
                    Console.WriteLine("Sifariş heyata kecmir: Kifayət qədər stok yoxdur!");
                }
                else
                {
                    product.Stock -= (byte)count;
                    OrderItem item = new OrderItem(product, count);
                    newOrder.Items.Add(item);
                    Console.WriteLine("Məhsul səbətə əlavə olundu.");
                }

                Console.Write("Davam etmək istəyirsiniz? (y/n): ");
                isOrdering = Console.ReadLine().ToLower() == "y";
            }

            if (newOrder.Items.Count > 0)
            {
                Orders.Add(newOrder);
                SaveOrdersToJson();
                UpdateFile();
                Console.WriteLine("Sifariş yaradıldı və Orders.json faylına yazıldı.");
            }
        }

     
        public void ShowAllOrders()
        {
            if (Orders.Count == 0) { Console.WriteLine("Sifariş yoxdur."); return; }
            foreach (var o in Orders)
            {
                Console.WriteLine($"ID: {o.Id} | Email: {o.Email} | Total: {o.Total} | Status: {o.Status}");
            }
        }

        public void ChangeOrderStatus(int id)
        {
            var order = Orders.FirstOrDefault(o => o.Id == id);
            if (order != null)
            {
                Console.WriteLine("Yeni status seçin: 0-Pending, 1-Completed, 2-Canceled");
                int statusIdx = int.Parse(Console.ReadLine());
                order.Status = (OrderStatus)statusIdx;
                SaveOrdersToJson();
                Console.WriteLine("Status dəyişdirildi.");
            }
            else Console.WriteLine("Sifariş tapılmadı.");
        }

        private void UpdateFile()
        {
            List<string> lines = Products.Select(p => $"{p.Id} | {p.Name} | {p.Price} | {p.Stock}").ToList();
            File.WriteAllLines(_filePath, lines);
        }

        private void SaveOrdersToJson()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Orders, options);
            File.WriteAllText(_orderFilePath, json);
        }
    }
}