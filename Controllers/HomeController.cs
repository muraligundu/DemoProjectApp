using Microsoft.AspNetCore.Mvc;

namespace DemoProjectApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HomeController : ControllerBase
    {
        [HttpGet(Name ="/getInfo")]
        public int GetIntInfo()
        {
            return 100;
        }
    }
}
