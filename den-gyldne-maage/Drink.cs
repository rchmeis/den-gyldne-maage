using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace den_gyldne_maage
{
    public enum DrinkSize { small=13, medium=25, large=35};
    public enum DrinkName { Fanta, Cola, Sprite};
    public class Drink
    {
        private DrinkName _name;       
        private DrinkSize _size;

        public Drink(DrinkName name, DrinkSize size)
        {
            Name = name;
            Size = size;
        }
        public DrinkSize Size
        {
            get { return _size; }
            private set { _size = value; }
        }
        public double Price
        {
            get { return (double)_size; }
        }
        public DrinkName Name
        {
            get { return _name; }
            private set { _name = value; }
        }
        public override string ToString()
        {
            return $"{Name,-25} Size: {Size,-20} Price: {Price,-15:F2}";
        }
    }
}
