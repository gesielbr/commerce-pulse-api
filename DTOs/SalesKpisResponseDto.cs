namespace commerce_pulse_api.DTOs;

public class SalesKpisResponseDto
{
    public decimal TotalRevenue { get; set; }
    public int Orders { get; set; }
    public int Customers { get; set; }
    public decimal AverageTicket { get; set; }
    public bool DatabaseConnection { get; set; }
}