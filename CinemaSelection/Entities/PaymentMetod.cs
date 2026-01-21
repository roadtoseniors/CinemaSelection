using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class PaymentMetod
{
    public int Id { get; set; }

    public string? PaymentMethod { get; set; }
    [JsonIgnore]
    
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
