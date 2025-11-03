using design_patterns_homework_8.Classes.Beverage;

internal class Program
{
    public static void Main(string[] args)
    {
        IBeverage coffee = new Coffee();
        Console.WriteLine($"{coffee.Description()}  {coffee.Price()}");

        while (true)
        {
            Console.WriteLine("Do you want to add Milk or Sugar?");
            var input = Console.ReadLine();
            
            switch (input)
            {
                case "milk":
                    coffee = new MilkDecorator(coffee);
                    Console.WriteLine($"{coffee.Description()}  {coffee.Price()}");
                    break;
                case "sugar":
                    coffee = new SugarDecorator(coffee);
                    Console.WriteLine($"{coffee.Description()}  {coffee.Price()}");
                    break;
                case "exit":
                    return;
                default:
                    Console.WriteLine("Invalid input, please try again");
                    break;
            }
        }
    }
}