namespace design_patterns_homework_8.Classes.Beverage;

public class Tea : IBeverage
{
    public string Description ()
    {
        return "Tea";
    }

    public decimal Price()
    {
        return 490m;
    }
}