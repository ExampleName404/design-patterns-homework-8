namespace design_patterns_homework_8.Classes.Beverage;

public class SugarDecorator : BeverageDecorator
{
    public SugarDecorator(IBeverage beverage) : base(beverage)
    {
    }

    public override decimal Price()
    {
        var cost = base.Price();
        return cost + 100m;
    }

    public override string Description()
    {
        var description = base.Description();
        return description + " with sugar";
    }
}