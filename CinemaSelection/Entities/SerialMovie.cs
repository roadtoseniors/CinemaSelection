using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class SerialMovie
{
    public int Id { get; set; }

    public string? SerialMovies { get; set; }
    [JsonIgnore]

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
