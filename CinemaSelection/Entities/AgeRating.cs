using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class AgeRating
{
    public int Id { get; set; }

    public int? AgeRating1 { get; set; }
    [JsonIgnore]

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
