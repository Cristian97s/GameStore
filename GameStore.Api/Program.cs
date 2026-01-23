using GameStore.Api.Dtos;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<GemeDto> games = [
    new (1,"Persona 3", "JRPG", 45.21M, new DateOnly(2020, 5, 1)),
    new (2,"Persona 4", "JRPG", 45.21M, new DateOnly(2022, 5, 1)),
    new (3,"Persona 5", "JRPG", 45.21M, new DateOnly(2024, 5, 1))
];

// GET /games
app.MapGet("/games", () => games);

// GET /games/1
app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id == id));

app.Run();