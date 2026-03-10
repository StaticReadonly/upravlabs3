using Microsoft.AspNetCore.Mvc;

namespace Lab3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MainController : ControllerBase
    {
        public IActionResult Get()
        {
            return Ok("Hello World!");
        }
    }
}
