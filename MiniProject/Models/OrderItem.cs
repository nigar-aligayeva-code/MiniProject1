using System;

namespace MiniProject.Models
{
    internal class OrderItem
    {
     
        private static int _count = 0;

      
        public int Id { get; private set; }
        public Product Product { get; set; }
        public int Count { get; set; }
        public decimal Price { get; set; }
        public decimal SubTotal => Count * Price;

   
        public OrderItem(Product product, int count)
        {
           
            if (count <= 0)
            {
                Console.WriteLine("Xəta: Say minimum 1 olmalıdır!");
                return;
            }

            if (product == null)
            {
                Console.WriteLine("Xəta: Məhsul tapılmadı!");
                return;
            }
            _count++;
            Id = _count;
            Product = product;
            Count = count;
            Price = product.Price;
        }
    }
}