namespace LivroPadroesProjeto;

public class Credito : IPagamento
{
    public void Payer(decimal valor)
    {
        Console.WriteLine($"Processando pagamento de R$ {valor} com Cartão de Crédito.");
    }
}