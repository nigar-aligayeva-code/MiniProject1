using System;
using System.Collections.Generic;

namespace MiniProject.Models
{
    internal class Product
    {
        private static int _count = 0;
        private static List<string> _allNames = new List<string>();
        private string _name;
        private decimal _price;
        private byte _stock;
        public int Id { get; private set; }

        public string Name
        {
            get => _name;
            set
            {
               
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }

                if (_allNames.Contains(value))
                {
                    return;
                }

                _name = value;
                _allNames.Add(value);
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value > 0)
                    _price = value;
            }
        }

        public byte Stock
        {
            get => _stock;
            set
            {
                if (value >= 0)
                    _stock = value;
            }
        }

        public Product(string name, decimal price, byte stock)
        {
            if (!string.IsNullOrWhiteSpace(name) && !_allNames.Contains(name) && price > 0)
            {
                _count++;
                Id = _count;
                Name = name;
                Price = price;
                Stock = stock;
            }
            
        }

        public void PrintInfo()
        {
            if (string.IsNullOrEmpty(Name)) return;
            string stockStatus = Stock == 0 ? " - Out of Stock" : "";
            Console.WriteLine($"[ID: {Id}] Ad: {Name} | Qiymət: {Price} AZN | Stok: {Stock}{stockStatus}");

        }
    }
}