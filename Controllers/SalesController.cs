using Microsoft.AspNetCore.Mvc;
using commerce_pulse_api.Services;

namespace commerce_pulse_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly SalesService _salesService;

        public SalesController(SalesService salesService)
        {
            _salesService = salesService;
        }

        [HttpGet("revenue-over-time")]
        public IActionResult GetRevenueOverTime()
        {
            var response = _salesService.GetRevenueOverTime();
            return Ok(response);
        }

        [HttpGet("kpis")]
        public IActionResult GetKpis()
        {
            var response = _salesService.GetKpis();
            return Ok(response);
        }
        [HttpGet("revenue-by-month")]
        public IActionResult GetRevenueByMonth()
        {
            var response = _salesService.GetRevenueByMonth();
            return Ok(response);
        }
    }
}