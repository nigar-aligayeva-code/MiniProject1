using System;
using System.Collections.Generic;
using MiniProject.Enums;

namespace MiniProject.Models
{
    public enum OrderStatus { Pending, Completed, Canceled }

    internal class Order
    {
        private static int _count = 0;
        public int Id { get; private set; }
        public List<OrderItem> Items { get; set; }
        public string Email { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime OrderedAt { get; set; }

        public decimal Total
        {
            get
            {
                decimal sum = 0;
                foreach (var item in Items) sum += item.SubTotal;
                return sum;
            }
        }

        public Order(string email)
        {
            _count++;
            Id = _count;
            Email = email;
            OrderedAt = DateTime.Now;
            Status = OrderStatus.Pending;
            Items = new List<OrderItem>();
        }

        public void AddItem(OrderItem item) => Items.Add(item);

        public void PrintOrderDetails()
        {
            Console.WriteLine($"\n--- SIFARIŞ №{Id} ---");
            Console.WriteLine($"Email: {Email} | Tarix: {OrderedAt}");
            foreach (var item in Items)
            {
                Console.WriteLine($"> {item.Product.Name} - {item.Count} ədəd x {item.Price} = {item.SubTotal} AZN");
            }
            Console.WriteLine($"YEKUN: {Total} AZN\n--------------------");
        }
    }
}