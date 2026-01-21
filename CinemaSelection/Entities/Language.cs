using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class Language
{
    public int Id { get; set; }

    public string? Language1 { get; set; }
    [JsonIgnore]
    
    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
