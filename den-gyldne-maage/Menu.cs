using System;
using System.Collections.Generic;
using System.Text;

namespace den_gyldne_maage
{
    public class Menu
    {
        private Burger _burger;
        private Drink _drink;
        private Fries _fries;
        public Menu(Drink softdrink, Burger burger, Fries fries)
        {
            Burger = burger;
            Drink = softdrink;
            Fries = fries;
        }
        public Burger Burger
        {
            get { return _burger; }
            private set { _burger = value; }
        }
        public Drink Drink
        {
            get { return _drink; }
            private set { _drink = value; }
        }
        public Fries Fries
        {
            get { return _fries; }
            private set { _fries = value; }
        }
        public double GetTotalPrice()
        {
            return Burger.Price + Drink.Price + Fries.Price;
        }
        public override string ToString()
        {
            return $"Your order: \nBurger: {Burger} \nFries: {Fries} \nSoft drink: {Drink}";
        }
    }
}
