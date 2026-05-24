using GrpcServerDemoAPP.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GrpcServerDemoAPP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly Greeter.GreeterClient _greeterServiceClient;

        public WeatherForecastController(Greeter.GreeterClient greeterServiceClient)
        {
            _greeterServiceClient = greeterServiceClient;
        }

        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        [HttpGet("GetWeatherForecast")]
        public IEnumerable<WeatherForecast> GetWeather()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("GetGreet")]
        public async Task<HelloReply> GetGreet()
        {
            var response = await _greeterServiceClient.SayHelloAsync(new HelloRequest { Name = "World" });
            return response;

        }
    }
}
