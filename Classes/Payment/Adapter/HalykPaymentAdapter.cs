namespace design_patterns_homework_8.Classes.Payment;

public class HalykPaymentAdapter : IPaymentProcessor // для теста
{
    private readonly HalykPaymentService _paymentService;

    public HalykPaymentAdapter(HalykPaymentService paymentService)
    {
        _paymentService = paymentService;
    }
    public void ProcessPayment(decimal amount)
    {
        var count = Convert.ToDouble(amount);
        _paymentService.MakeTransaction(count);
        _paymentService.Pay(amount);
    }
    
}