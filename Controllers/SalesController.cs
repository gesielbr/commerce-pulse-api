using Microsoft.AspNetCore.Mvc;
using commerce_pulse_api.Database;

namespace commerce_pulse_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SalesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("revenue-over-time")]
        public IActionResult GetRevenueOverTime()
        {
            var data = _context.Orders
                .Where(o => o.Status == "completed" && o.CreatedAtTs != null)
                .GroupBy(o => o.CreatedAtTs!.Value.Date)
                .Select(g => new
                {
                    date = g.Key,
                    revenue = g.Sum(x => x.AmountNumeric ?? 0)
                })
                .OrderBy(x => x.date)
                .ToList();

            var response = new
            {
                labels = data.Select(x => x.date.ToString("dd/MM")).ToArray(),
                data = data.Select(x => x.revenue).ToArray()
            };

            return Ok(response);
        }

        [HttpGet("kpis")]
        public IActionResult GetKpis()
        {
            var canConnect = _context.Database.CanConnect();

            var completedTransactions = _context.Orders
                .Where(order => order.Status == "completed");

            var totalOrders = completedTransactions.Count();

            var totalRevenue = completedTransactions
                .Sum(order => order.AmountNumeric ?? 0);

            var totalCustomers = completedTransactions
                .Where(order => order.UserId != null)
                .Select(order => order.UserId)
                .Distinct()
                .Count();

            var averageTicket = totalOrders > 0
                ? totalRevenue / totalOrders
                : 0;

            var response = new
            {
                totalRevenue,
                orders = totalOrders,
                customers = totalCustomers,
                averageTicket,
                databaseConnection = canConnect
            };

            return Ok(response);
        }
        [HttpGet("revenue-by-month")]
        public IActionResult GetRevenueByMonth()
        {
            var data = _context.Orders
                .Where(o => o.Status == "completed" && o.CreatedAtTs != null)
                .GroupBy(o => new
                {
                    o.CreatedAtTs!.Value.Year,
                    o.CreatedAtTs!.Value.Month
                })
                .Select(g => new
                {
                    year = g.Key.Year,
                    month = g.Key.Month,
                    revenue = g.Sum(x => x.AmountNumeric ?? 0)
                })
                .OrderBy(x => x.year)
                .ThenBy(x => x.month)
                .ToList();

            var response = new
            {
                labels = data.Select(x => $"{x.month:00}/{x.year}").ToArray(),
                data = data.Select(x => x.revenue).ToArray()
            };

            return Ok(response);
        }
    }
}