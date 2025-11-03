namespace design_patterns_homework_8.Classes.Payment;

public class StripePaymentAdapter : IPaymentProcessor
{
    private readonly StripePaymentService _paymentService;

    public StripePaymentAdapter(StripePaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public void ProcessPayment(decimal amount)
    {
        var count = Convert.ToDouble(amount);
        _paymentService.MakeTransaction(count);
    }
}