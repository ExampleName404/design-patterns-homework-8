namespace design_patterns_homework_8.Classes.Beverage;

public abstract class BeverageDecorator : IBeverage
{
    protected readonly IBeverage _beverage;

    protected BeverageDecorator(IBeverage beverage)
    {
        _beverage = beverage;
    }

    public virtual decimal Price()
    {
        return _beverage.Price();
    }

    public virtual string Description()
    {
        return _beverage.Description();
    }
}