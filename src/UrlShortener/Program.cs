using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddAWSLambdaHosting(LambdaEventSource.HttpApi);

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI();

// POST /shorten
app.MapPost("/shorten", async (string longUrl, AppDbContext db, HttpContext ctx) =>
{
    if (!Uri.TryCreate(longUrl, UriKind.Absolute, out _))
        return Results.BadRequest("URL inválida.");

    var code = Guid.NewGuid().ToString()[..7];
    var shortened = new ShortenedUrl
    {
        Id = Guid.NewGuid(),
        LongUrl = longUrl,
        Code = code,
        CreatedAt = DateTime.UtcNow
    };

    db.ShortenedUrls.Add(shortened);
    await db.SaveChangesAsync();

    var shortUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}/{code}";
    return Results.Ok(shortUrl);
});

// GET /{code}
app.MapGet("/{code}", async (string code, AppDbContext db) =>
{
    var url = await db.ShortenedUrls.FirstOrDefaultAsync(u => u.Code == code);
    return url is null ? Results.NotFound() : Results.Redirect(url.LongUrl);
});

app.Run();