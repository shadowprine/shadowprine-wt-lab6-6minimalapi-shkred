using System.ComponentModel.DataAnnotations;
using WtLab6Music.MinimalApi.Data;
using WtLab6Music.MinimalApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger(options =>
    options.RouteTemplate = "openapi/{documentName}.json");

app.MapGet("/", () =>
        Results.Text("Minimal API работает!", "text/plain; charset=utf-8"))
    .WithName("GetRoot")
    .WithSummary("Проверить работу приложения")
    .Produces<string>(StatusCodes.Status200OK);

app.MapGet("/api/info", () => Results.Ok(new
    {
        Application = "Music Library API",
        Domain = "Музыкальный сервис / медиатека",
        Technology = "ASP.NET Core Minimal API",
        Version = "1.0",
        Variant = 13
    }))
    .WithName("GetApiInfo")
    .WithSummary("Получить информацию о приложении")
    .Produces(StatusCodes.Status200OK);

var tracks = app.MapGroup("/api/tracks").WithTags("Tracks");

tracks.MapGet("/", (string? search) =>
        Results.Ok(TrackStore.GetAll(search)))
    .WithName("GetTracks")
    .WithSummary("Получить список треков или выполнить поиск")
    .Produces<List<Track>>(StatusCodes.Status200OK);

tracks.MapGet("/{id:int}", (int id) =>
    {
        Track? track = TrackStore.GetById(id);
        if (track is null)
            return (IResult)Results.NotFound();

        return (IResult)Results.Ok(track);
    })
    .WithName("GetTrackById")
    .WithSummary("Получить музыкальный трек по идентификатору")
    .Produces<Track>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound);

tracks.MapPost("/", (TrackInputModel input) =>
    {
        Dictionary<string, string[]>? errors = Validate(input);
        if (errors is not null)
            return (IResult)Results.ValidationProblem(errors);

        Track created = TrackStore.Add(input);
        return (IResult)Results.Created($"/api/tracks/{created.Id}", created);
    })
    .WithName("CreateTrack")
    .WithSummary("Создать музыкальный трек")
    .Produces<Track>(StatusCodes.Status201Created)
    .ProducesValidationProblem(StatusCodes.Status400BadRequest);

tracks.MapPut("/{id:int}", (int id, TrackInputModel input) =>
    {
        Dictionary<string, string[]>? errors = Validate(input);
        if (errors is not null)
            return (IResult)Results.ValidationProblem(errors);

        Track? updated = TrackStore.Update(id, input);
        if (updated is null)
            return (IResult)Results.NotFound();

        return (IResult)Results.Ok(updated);
    })
    .WithName("UpdateTrack")
    .WithSummary("Изменить музыкальный трек")
    .Produces<Track>(StatusCodes.Status200OK)
    .ProducesValidationProblem(StatusCodes.Status400BadRequest)
    .Produces(StatusCodes.Status404NotFound);

tracks.MapDelete("/{id:int}", (int id) =>
    {
        if (!TrackStore.Delete(id))
            return (IResult)Results.NotFound();

        return (IResult)Results.NoContent();
    })
    .WithName("DeleteTrack")
    .WithSummary("Удалить музыкальный трек")
    .Produces(StatusCodes.Status204NoContent)
    .Produces(StatusCodes.Status404NotFound);

string port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");

static Dictionary<string, string[]>? Validate(TrackInputModel input)
{
    var validationResults = new List<ValidationResult>();
    var validationContext = new ValidationContext(input);
    bool isValid = Validator.TryValidateObject(
        input, validationContext, validationResults, validateAllProperties: true);

    if (isValid)
        return null;

    return validationResults
        .SelectMany(result =>
        {
            string[] members = result.MemberNames.Any()
                ? result.MemberNames.ToArray()
                : new[] { string.Empty };

            return members.Select(member => new
            {
                Member = member,
                Message = result.ErrorMessage ?? "Некорректное значение."
            });
        })
        .GroupBy(item => item.Member)
        .ToDictionary(
            group => group.Key,
            group => group.Select(item => item.Message).ToArray());
}
