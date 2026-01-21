using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class Ganre
{
    public int Id { get; set; }

    public string? Genre { get; set; }
    [JsonIgnore]
    
    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
