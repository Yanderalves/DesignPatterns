namespace LivroPadroesProjeto.Observer.Models;

public class DisplayHumidity : IObserver<DataTransfered>
{
    public void OnCompleted()
    {
        Console.WriteLine("Operação finalizada");
    }

    public void OnError(Exception error)
    {
        Console.WriteLine(error.Message);
    }

    public void OnNext(DataTransfered data)
    {
        Console.WriteLine($"A umidade atual é de {data.humidity:F} C°");
    }
}