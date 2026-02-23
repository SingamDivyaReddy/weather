using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace weather.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public string Display()
        {
            return "Backend is working";
        }
        [HttpGet("{name}")]//it accepts parameter from the route
        //public string Display(string name)
        //{
        //    //return "Hello "+name;
        //}
        //Instead of returning string we need to return the object
        public IActionResult Display(string name)
        {
            return Ok(new
            {
                message = "Hello " + name,
                currenttime = DateTime.Now
            });
        }
    }
}
