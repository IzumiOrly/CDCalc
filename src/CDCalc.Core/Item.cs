using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace CDCalc.Core
{
    public readonly record struct Item
    {
        
        [JsonInclude]
        private int Id { get; init; }
        
        [JsonInclude]
        private string Name { get; init; }
        
        [JsonInclude]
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
