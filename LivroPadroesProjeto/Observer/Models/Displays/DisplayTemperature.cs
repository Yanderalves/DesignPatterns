namespace LivroPadroesProjeto.Observer.Models;

public class DisplayTemperature : IObserver<DataTransfered>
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
        Console.WriteLine($"A temperatura atual tá {data.temperature:F}C");
    }
}