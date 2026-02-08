using Microsoft.AspNetCore.Mvc;
using GreetingsApi.Services;

namespace GreetingsApi.Controllers
{
    [ApiController]
    [Route("grettings")]
    public class GrettingsController : ControllerBase
    {
        private readonly IGreetingService _greetingService;

        public GrettingsController(IGreetingService greetingService)
        {
            _greetingService = greetingService;
        }

        [HttpGet]
        public IActionResult Greeting()
        {
            var message = _greetingService.GetGreeting();
            return Ok(message);
        }
    }
}