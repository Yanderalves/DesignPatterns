namespace LivroPadroesProjeto;

public class Boleto : IPagamento
{
    public void Payer(decimal valor)
    {
        Console.WriteLine($"Processando pagamento de R$ {valor} com Boleto.");
    }
}