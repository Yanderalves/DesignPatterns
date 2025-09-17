using LivroPadroesProjeto.Observer.Models;

var weatherData = new WeatherData();

var firstDisplay = new DisplayTemperature();
var secondDisplay = new DisplayPressure();
var thirdDisplay = new DisplayHumidity();

var firstUnsubcribe = weatherData.Subscribe(firstDisplay);
var secondUnsubcribe = weatherData.Subscribe(secondDisplay);
var thirdUnsubcribe = weatherData.Subscribe(thirdDisplay);

weatherData.SetMeasurements(1,2,3);
weatherData.SetMeasurements(89,34,4);

secondUnsubcribe.Dispose();

weatherData.SetMeasurements(7,7,7);




