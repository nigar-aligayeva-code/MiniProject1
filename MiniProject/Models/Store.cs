using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MiniProject.Models
{
    internal class Store
    {
        public List<Product> Products { get; set; } = new List<Product>();
        private readonly string _filePath = "database.txt";

        // 1. Create Product
        public void CreateProduct(string name, decimal price, byte stock)
        {
            // Şərt: Price və Stock mənfi ola bilməz, Price 0 ola bilməz
            if (price <= 0 || stock < 0)
            {
                Console.WriteLine("Xəta: Qiymət və ya stok düzgün deyil!");
                return;
            }

            Product p = new Product(name, price, stock);

            // Product klassı öz daxilində adın unikal olmasını yoxlayır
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

        // 2. Delete Product
        public void DeleteProduct(int id)
        {
            var product = Products.FirstOrDefault(x => x.Id == id);
            if (product != null)
            {
                Products.Remove(product);
                UpdateFile(); // Sildikdən sonra faylı yeniləyirik
                Console.WriteLine("Məhsul silindi.");
            }
            else Console.WriteLine("Məhsul tapılmadı.");
        }

        // 3. Get Product By Id
        public void GetProductById(int id)
        {
            var p = Products.FirstOrDefault(x => x.Id == id);
            if (p != null) p.PrintInfo();
            else Console.WriteLine("Məhsul tapılmadı.");
        }

        // 4. Show All Products
        public void ShowAllProducts()
        {
            if (Products.Count == 0) { Console.WriteLine("Siyahı boşdur."); return; }

            foreach (var p in Products)
            {
                string status = p.Stock == 0 ? " - Out of Stock" : "";
                Console.WriteLine($"ID: {p.Id}, Ad: {p.Name}, Qiymət: {p.Price}, Stok: {p.Stock}{status}");
            }
        }

        // 5. Refill Product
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
            else
            {
                Console.WriteLine("Product not found. Əsas səhifəyə qayıdılır...");
            }
        }

        // Faylı həmişə siyahıdakı son vəziyyətə görə yeniləyən metod
        private void UpdateFile()
        {
            List<string> lines = new List<string>();
            foreach (var p in Products)
            {
                lines.Add($"{p.Id} | {p.Name} | {p.Price} | {p.Stock}");
            }
            File.WriteAllLines(_filePath, lines);
        }
    }
}