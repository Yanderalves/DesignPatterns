namespace LivroPadroesProjeto;

public class Paypal : IPagamento
{
    public void Payer(decimal valor)
    {
        Console.WriteLine($"Processando pagamento de R$ {valor} com PayPal.");
    }
}