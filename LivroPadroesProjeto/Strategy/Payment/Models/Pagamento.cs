namespace LivroPadroesProjeto;

public class Pagamento
{
    private IPagamento  _pagamento;

    public Pagamento(IPagamento pagamento)
    {
        _pagamento = pagamento;
    }

    public void RealizarPagamento(decimal valor)
    {
        _pagamento.Payer(valor);
    }

    public void SetMetodoPagamento(IPagamento pagamento)
    {
        _pagamento = pagamento;
    }
}