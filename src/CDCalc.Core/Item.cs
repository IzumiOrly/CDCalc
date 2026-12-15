using System;
using System.Collections.Generic;
using System.Text;

namespace CDCalc.Core
{
    public record Item
    {
        private int Id { get; init; }
        private string Name { get; init; }
        private float Price { get; init; }

        public Item(int id, string name, float price)
        {
            this.Id = id;
            this.Name = name;
            this.Price = price;
        }
        
        public int GetId()
        {
            return Id;
        }

        public string GetName()
        {
            return Name;
        }

        public float GetPrice()
        {
            return Price;
        }
        
    }
}
