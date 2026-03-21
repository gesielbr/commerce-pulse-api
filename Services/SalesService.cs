using commerce_pulse_api.Database;
using commerce_pulse_api.DTOs;

namespace commerce_pulse_api.Services;

public class SalesService
{
    private readonly AppDbContext _context;

    public SalesService(AppDbContext context)
    {
        _context = context;
    }

    public SalesKpisResponseDto GetKpis()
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

        return new SalesKpisResponseDto
        {
            TotalRevenue = totalRevenue,
            Orders = totalOrders,
            Customers = totalCustomers,
            AverageTicket = averageTicket,
            DatabaseConnection = canConnect
        };
    }

    public object GetRevenueOverTime()
    {
        var data = _context.Orders
            .Where(o => o.Status == "completed" && o.CreatedAtTs != null)
            .GroupBy(o => o.CreatedAtTs!.Value.Date)
            .Select(g => new
            {
                Date = g.Key,
                Revenue = g.Sum(x => x.AmountNumeric ?? 0)
            })
            .OrderBy(x => x.Date)
            .ToList();

        return new
        {
            labels = data.Select(x => x.Date.ToString("dd/MM")).ToArray(),
            data = data.Select(x => x.Revenue).ToArray()
        };
    }
    public object GetRevenueByMonth()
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
                Year = g.Key.Year,
                Month = g.Key.Month,
                Revenue = g.Sum(x => x.AmountNumeric ?? 0)
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToList();

        return new
        {
            labels = data.Select(x => $"{x.Month:00}/{x.Year}").ToArray(),
            data = data.Select(x => x.Revenue).ToArray()
        };
    }
}