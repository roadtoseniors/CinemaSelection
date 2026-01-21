using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class Format
{
    public int Id { get; set; }

    public string? Format1 { get; set; }
    [JsonIgnore]
    
    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
