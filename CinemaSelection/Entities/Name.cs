using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class Name
{
    public int Id { get; set; }

    public string? Name1 { get; set; }
    [JsonIgnore]

    public virtual ICollection<Hall> Halls { get; set; } = new List<Hall>();
}
