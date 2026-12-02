using System.Text.Json.Serialization;
using ClaimTrack.Claims;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ClaimsDb>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("ClaimsDb")));
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.MapOpenApi();
app.UseCors();

// Story 2: list claims, newest first, optional status filter
app.MapGet("/claims", async (ClaimsDb db, ClaimStatus? status) =>
    await db.Claims
        .Where(c => status == null || c.Status == status)
        .OrderByDescending(c => c.CreatedAt)
        .ToListAsync());

// One claim with its history (story 4)
app.MapGet("/claims/{id:int}", async (int id, ClaimsDb db) =>
    await db.Claims.Include(c => c.History).FirstOrDefaultAsync(c => c.Id == id)
        is { } claim ? Results.Ok(claim) : Results.NotFound());

// Story 1: file a claim
app.MapPost("/claims", async (NewClaim input, ClaimsDb db) =>
{
    if (string.IsNullOrWhiteSpace(input.PlateNumber) ||
        string.IsNullOrWhiteSpace(input.Location) ||
        string.IsNullOrWhiteSpace(input.Description))
        return Results.BadRequest("Plate, location and description are required.");

    var claim = new Claim
    {
        PlateNumber = input.PlateNumber.Trim().ToUpper(),
        IncidentDate = input.IncidentDate,
        Location = input.Location,
        Description = input.Description
    };
    db.Claims.Add(claim);
    await db.SaveChangesAsync();
    return Results.Created($"/claims/{claim.Id}", claim);
});

// Stories 3 and 4: change status and record who did it
app.MapPost("/claims/{id:int}/status", async (int id, StatusUpdate input, ClaimsDb db) =>
{
    var claim = await db.Claims.Include(c => c.History).FirstOrDefaultAsync(c => c.Id == id);
    if (claim is null) return Results.NotFound();

    try { claim.ChangeStatus(input.Status, input.ChangedBy); }
    catch (InvalidOperationException ex) { return Results.BadRequest(ex.Message); }

    await db.SaveChangesAsync();
    return Results.Ok(claim);
});

app.Run();

public record NewClaim(string PlateNumber, DateOnly IncidentDate, string Location, string Description);
public record StatusUpdate(ClaimStatus Status, string ChangedBy);