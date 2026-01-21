using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class Ticket
{
    public int Id { get; set; }

    public string? Timestamp { get; set; }
    [JsonIgnore]
    
    public int? MovieId { get; set; }

    public string? TotalPrice { get; set; }

    public int? Quantity { get; set; }

    public int? PaymentMethod { get; set; }

    public int? SeatRow { get; set; }

    public int? SeatNumber { get; set; }

    public virtual SerialMovie? Movie { get; set; }

    public virtual PaymentMetod? PaymentMethodNavigation { get; set; }
}
