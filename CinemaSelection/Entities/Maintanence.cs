using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class Maintanence
{
    public int Id { get; set; }

    public string? Date { get; set; }

    public int? IssuesFound { get; set; }
    [JsonIgnore]
    
    public int? HallId { get; set; }

    public string? FullName { get; set; }

    public string? WorkDescription { get; set; }

    public virtual SerialHall? Hall { get; set; }

    public virtual IssuesFound? IssuesFoundNavigation { get; set; }
}
