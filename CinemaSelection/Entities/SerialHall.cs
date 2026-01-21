using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class SerialHall
{
    public int Id { get; set; }

    public string? SerialHalls { get; set; }
    [JsonIgnore]
    public virtual ICollection<Maintanence> Maintanences { get; set; } = new List<Maintanence>();
    [JsonIgnore]
    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
