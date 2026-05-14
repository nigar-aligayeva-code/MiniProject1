using System;

namespace MiniProject.Models
{
    class Program
    {
        static void Main(string[] args)
        {
          
            Product p1 = new Product("iPhone 15", 2500m, 10);
            Product p2 = new Product("MacBook Air", 3200m, 5);

     
            OrderItem item1 = new OrderItem(p1, 2); 
            OrderItem item2 = new OrderItem(p2, 1); 

          
            Order myOrder = new Order("test@mail.com");
            myOrder.AddItem(item1);
            myOrder.AddItem(item2);

            
            myOrder.PrintOrderDetails();

            Console.WriteLine("Davam etmək üçün hər hansı düyməyə basın...");
            Console.ReadKey();
        }
    }
}