using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class SoundSystem
{
    public int Id { get; set; }

    public string? SoundSystem1 { get; set; }
    [JsonIgnore]

    public virtual ICollection<Hall> Halls { get; set; } = new List<Hall>();
}
