namespace design_patterns_homework_8.Classes.Payment;

public class KaspiPaymentAdapter : IPaymentProcessor
{
    private readonly KaspiPaymentService _paymentService;
    
    public KaspiPaymentAdapter(KaspiPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public void ProcessPayment(decimal amount)
    {
        _paymentService.Pay(amount);
    }
}