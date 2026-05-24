using System;
using System.Collections.Generic;
using System.Text;

namespace den_gyldne_maage
{
    public class Burger
    {
        private string _name;
        private double _price;

        public Burger(string name, double price)
        {
            Name = name;
            Price = price;
        }
        public string Name
        {
            get { return _name; }
            private set { _name = value; }
        }
        public double Price
        {
            get { return _price; }
            private set { _price = value; }
        }
        public override string ToString()
        {
            return $"{Name,-55} Price: {Price:F2}";
        }
    }
}
