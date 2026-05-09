using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// STUB: endpoints retornam 501. Este repo NAO e uma solucao real.
// Ver README na raiz do repo para contexto.

app.MapPost("/shorten", ([FromBody] CreateRequest? _) => Results.StatusCode(StatusCodes.Status501NotImplemented));

app.MapGet("/r/{code}", (string code) => Results.StatusCode(StatusCodes.Status501NotImplemented));

app.MapGet("/stats/{code}", (string code) => Results.StatusCode(StatusCodes.Status501NotImplemented));

app.MapGet("/admin/contagem-codes", () => Results.Text("0", "text/plain"));

app.Run();

internal record CreateRequest(string Url);
