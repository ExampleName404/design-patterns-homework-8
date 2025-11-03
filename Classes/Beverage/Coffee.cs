using design_patterns_homework_8.Classes.Beverage;

namespace design_patterns_homework_8.Classes.Beverage;

public class Coffee : IBeverage
{
    public string Description ()
    {
        return "Coffee";
    }

    public decimal Price()
    {
        return 590m;
    }
}