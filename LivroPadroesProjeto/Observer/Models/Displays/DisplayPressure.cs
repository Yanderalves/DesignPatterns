namespace LivroPadroesProjeto.Observer.Models;

public class DisplayPressure : IObserver<DataTransfered>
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
        Console.WriteLine($"A pressão atual é de {data.pressure:F}C");
    }
}