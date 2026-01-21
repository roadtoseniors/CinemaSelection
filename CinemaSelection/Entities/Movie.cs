using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaSelection.Entities;

public partial class Movie
{
    public int Id { get; set; }

    public string? SerialMovies { get; set; }

    public string? Title { get; set; }

    public string? Director { get; set; }

    public int? Genre { get; set; }

    public int? DurationMin { get; set; }

    public int? AgeRating { get; set; }

    public string? Description { get; set; }
    [JsonIgnore]
    
    public int? HallId { get; set; }

    public string? SessionTime { get; set; }

    public int? Price { get; set; }

    public int? AvailableSeats { get; set; }

    public int? MinSeatsAlert { get; set; }

    public string? PopularityIndex { get; set; }

    public int? Language { get; set; }

    public int? Format { get; set; }

    public virtual AgeRating? AgeRatingNavigation { get; set; }

    public virtual Format? FormatNavigation { get; set; }

    public virtual Ganre? GenreNavigation { get; set; }

    public virtual SerialHall? Hall { get; set; }

    public virtual Language? LanguageNavigation { get; set; }
}
