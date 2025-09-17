namespace LivroPadroesProjeto.Observer.Models;

public class WeatherData
{
    private readonly List<IObserver<DataTransfered>> _observers = new();
    private float Temperature { get; set; }
    private float Humidity { get; set; }
    private float Pressure { get; set; }
    
    public IDisposable Subscribe(IObserver<DataTransfered> observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
        return new Unsubscribe(_observers, observer);
    }

    private void NotifyObservers()
    {
        var data = new  DataTransfered(Temperature, Humidity, Pressure);
        Console.WriteLine($"\n--- A estação está enviando uma nova notificação com os valores: {Temperature}, {Humidity}, {Pressure} ---");
        foreach (var observer in _observers)
        {
            observer.OnNext(data);
        }
    }

    public void SetMeasurements(float temperature, float humidity, float pressure)
    {
        Temperature = temperature;
        Humidity = humidity;
        Pressure = pressure;
        NotifyObservers();
    }
}