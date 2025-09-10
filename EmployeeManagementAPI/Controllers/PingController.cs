using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PingController : ControllerBase
    {
        [HttpGet]
        public IActionResult Ping()
        {
            return Ok(new 
            { 
                message = "API is running", 
                timestamp = DateTime.UtcNow,
                version = "1.0.0"
            });
        }
    }
}
