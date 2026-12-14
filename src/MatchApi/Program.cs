using MatchApi;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<MatchDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/health");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var matches = app.MapGroup("/Matches");

matches.MapPost("/", async (CreateMatchRequest request, MatchDbContext db) => 
{
    if (string.IsNullOrWhiteSpace(request.HomeTeam) || string.IsNullOrWhiteSpace(request.AwayTeam)) return Results.BadRequest("Both teams are required.");
    
    var home = request.HomeTeam.Trim();
    var away = request.AwayTeam.Trim();
    if (home == away) return Results.BadRequest("A team can't play itself.");

    var match = new Match { HomeTeam = home, AwayTeam = away };
    db.Matches.Add(match);
    await db.SaveChangesAsync();
    
    return Results.Created($"/matches/{match.Id}", match.ToResponse());
});

matches.MapGet("/{id:guid}", async (Guid id, MatchDbContext db) =>
{
    var match = await db.Matches.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
    return match is null ? Results.NotFound() : Results.Ok(match.ToResponse);
});

matches.MapGet("/", async (MatchDbContext db) =>
{
    var list = await db.Matches
        .AsNoTracking()
        .OrderByDescending(m => m.CreatedAt)
        .Take(50)
        .ToListAsync();

    return Results.Ok(list.Select(m => m.ToResponse()));
});

app.Run();
