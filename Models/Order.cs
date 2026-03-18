using System.ComponentModel.DataAnnotations.Schema;

namespace commerce_pulse_api.Models;

[Table("transaction")]
public class Order
{
    [Column("id")]
    public string? Id { get; set; }

    [Column("user_id")]
    public string? UserId { get; set; }

    [Column("product_id")]
    public string? ProductId { get; set; }

    [Column("amount_numeric")]
    public decimal? AmountNumeric { get; set; }

    [Column("currency")]
    public string? Currency { get; set; }

    [Column("status")]
    public string? Status { get; set; }

    [Column("payment_method")]
    public string? PaymentMethod { get; set; }

    [Column("category")]
    public string? Category { get; set; }

    [Column("created_at_ts")]
    public DateTime? CreatedAtTs { get; set; }
}