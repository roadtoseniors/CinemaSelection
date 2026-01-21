using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class IssuesFound
{
    public int Id { get; set; }

    public string? IssuesFound1 { get; set; }
    [JsonIgnore]

    public virtual ICollection<Maintanence> Maintanences { get; set; } = new List<Maintanence>();
}
