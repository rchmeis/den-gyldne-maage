namespace den_gyldne_maage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Burger burger = new Burger("BigMac", 79);
            Drink drink = new Drink(DrinkName.Fanta, DrinkSize.large);
            Fries fries = new Fries(true, FriesSize.xlarge);
            Menu menu = new Menu(drink, burger, fries);

            Console.WriteLine(menu);
            Console.WriteLine(menu.GetTotalPrice());

        }
    }
}
