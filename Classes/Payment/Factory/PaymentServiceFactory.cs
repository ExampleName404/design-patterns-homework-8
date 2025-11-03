namespace design_patterns_homework_8.Classes.Payment;

public class PaymentServiceFactory
{
    public static IPaymentProcessor PaymentProcessor(string type)
    {
        switch (type)
        {
            case "Kaspi":
                return new KaspiPaymentAdapter(new KaspiPaymentService());
            case "Stripe":
                return new StripePaymentAdapter(new StripePaymentService());
            case "Halyk": // просто для закрепления
                return new HalykPaymentAdapter(new HalykPaymentService());
            
            default:
                throw new NotSupportedException($"Payment type {type} not supported");
        }
    }
}