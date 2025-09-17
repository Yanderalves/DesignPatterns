namespace LivroPadroesProjeto.Observer.Models;

public class Unsubscribe : IDisposable
{
    private readonly IObserver<DataTransfered> _observer;
    private readonly List<IObserver<DataTransfered>> _observers;
    
    public Unsubscribe(List<IObserver<DataTransfered>> observers, IObserver<DataTransfered> observer)
    {
        _observers = observers;
        _observer = observer;
    }
    
    public void Dispose()
    {
        var isRemoved =  _observers.Remove(_observer);
        Console.WriteLine(isRemoved ? $"Observer removido: {_observer.GetType().Name}" : $"Observer não encontrado.");
    }
}