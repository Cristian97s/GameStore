using GameStore.Api.Dtos;

const string GetGameEndpointName = "GetGame";
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<GameDto> games = [
    new (1,"Persona 3", "JRPG", 45.21M, new DateOnly(2020, 5, 1)),
    new (2,"Persona 4", "JRPG", 45.21M, new DateOnly(2022, 5, 1)),
    new (3,"Persona 5", "JRPG", 45.21M, new DateOnly(2024, 5, 1))
];

// GET /games
app.MapGet("/games", () => games);

// GET /games/1
app.MapGet("/games/{id}", (int id) => games.Find(game => game.Id == id)).WithName(GetGameEndpointName);

// POST /games
app.MapPost("/games", (CreateGameDto newGame) =>
{
    GameDto game = new(
        games.Count + 1,
        newGame.Name,
        newGame.Genre,
        newGame.Price,
        newGame.ReleaseDate
    );

    games.Add(game);

    return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game);
});

// Put /games/1
app.MapPut("/games/{id}", (int id, UpdateGameDto updateGame) =>
{
    var index = games.FindIndex(game => game.Id == id);
    // esta es una ruta estatica y si tenemos muchos hilos que intentan entrar ira mal
    games[index] = new GameDto(
        id,
        updateGame.Name,
        updateGame.Genre,
        updateGame.Price,
        updateGame.ReleaseDate
    );

    return Results.NoContent();
} );

// DELETE /games/1
app.MapDelete("/games/{id}", (int id) =>
{
   games.RemoveAll(games => games.Id == id);

   return Results.NoContent();
});

app.Run();