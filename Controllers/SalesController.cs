using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        [HttpGet("summary")]
        public IActionResult GetSummary()
        {
            var response = new
            {
                labels = new[] { "Seg", "Ter", "Qua", "Qui" },
                data = new[] { 1200, 900, 1500, 1800 }
            };

            return Ok(response);
        }
    }
}