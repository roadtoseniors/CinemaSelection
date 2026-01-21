using CinemaSelection.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MyDbContext>();
builder.Services.AddCors();

var app = builder.Build();

app.UseCors(builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

app.MapGet("/api/age_ratings", (MyDbContext context) =>
{
    return context.AgeRatings.ToList();
});

app.MapGet("/api/air_conditions", (MyDbContext context) =>
{
    return context.AirConditionings.ToList();
});

app.MapGet("/api/cinema_names", (MyDbContext context) =>
{
    return context.CinemaNames.ToList();
});

app.MapGet("/api/formats", (MyDbContext context) =>
{
    return context.Formats.ToList();
});

app.MapGet("/api/ganres", (MyDbContext context) =>
{
    return context.Ganres.ToList();
});

app.MapGet("/api/hall_types", (MyDbContext context) =>
{
    return context.HallTypes.ToList();
});

app.MapGet("/api/halls", (MyDbContext context) =>
{
    return context.Halls.ToList();
});

app.MapGet("/api/issues_founds", (MyDbContext context) =>
{
    return context.IssuesFounds.ToList();
});

app.MapGet("/api/languages", (MyDbContext context) =>
{
    return context.Languages.ToList();
});

app.MapGet("/api/maintanences", (MyDbContext context) =>
{
    return context.Maintanences.ToList();
});

app.MapGet("/api/movies", (MyDbContext context) =>
{
    return context.Movies.ToList();
});

app.MapGet("/api/names", (MyDbContext context) =>
{
    return context.Names.ToList();
});

app.MapGet("/api/payment_types", (MyDbContext context) =>
{
    return context.PaymentMetods.ToList();
});

app.MapGet("/api/roles", (MyDbContext context) =>
{
    return context.Roles.ToList();
});

app.MapGet("/api/screen_types", (MyDbContext context) =>
{
    return context.ScreenTypes.ToList();
});

app.MapGet("/api/serial_halls", (MyDbContext context) =>
{
    return context.SerialHalls.ToList();
});

app.MapGet("/api/serial_movies", (MyDbContext context) =>
{
    return context.SerialMovies.ToList();
});

app.MapGet("/api/serial_users", (MyDbContext context) =>
{
    return context.SerialUsers.ToList();
});

app.MapGet("/api/sound_systems", (MyDbContext context) =>
{
    return context.SoundSystems.ToList();
});

app.MapGet("/api/statuses", (MyDbContext context) =>
{
    return context.Statuses.ToList();
});

app.MapGet("/api/tickets", (MyDbContext context) =>
{
    return context.Tickets.ToList();
});

app.MapGet("/api/users", (MyDbContext context) =>
{
    return context.Users.ToList();
});

app.MapGet("/api/worling_houses", (MyDbContext context) =>
{
    return context.WorkingHouses.ToList();
});

app.Run();
