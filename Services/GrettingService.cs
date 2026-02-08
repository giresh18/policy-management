namespace GreetingsApi.Services
{
    public interface IGreetingService
    {
        string GetGreeting();
    }
    public class GreetingService : IGreetingService
    {
        public string GetGreeting() => "Hello, world";
    }
}

