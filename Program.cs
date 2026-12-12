// ASP.NET Core minimal API: grooming-product inventory service (lab).
// Authored in C#; logic verified via Python mirror (no .NET SDK in sandbox).
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var store = new ConcurrentDictionary<int, Product>();

app.MapPost("/products", (ProductInput input) =>
{
    if (string.IsNullOrWhiteSpace(input.Name) || input.Price < 0 || input.Stock < 0)
        return Results.BadRequest(new { error = "name required; price/stock >= 0" });
    var id = store.Count == 0 ? 1 : store.Keys.Max() + 1;
    var product = new Product(id, input.Name.Trim(), input.Price, input.Stock);
    store[id] = product;
    return Results.Created($"/products/{id}", product);
});

app.MapGet("/products", () => Results.Ok(store.Values.OrderBy(p => p.Id)));
app.MapGet("/products/{id:int}", (int id) =>
    store.TryGetValue(id, out var p) ? Results.Ok(p) : Results.NotFound());
app.MapPost("/products/{id:int}/sell", (int id, SellInput input) =>
{
    if (!store.TryGetValue(id, out var p)) return Results.NotFound();
    if (input.Quantity <= 0) return Results.BadRequest(new { error = "quantity > 0" });
    if (input.Quantity > p.Stock) return Results.BadRequest(new { error = "insufficient stock" });
    var updated = p with { Stock = p.Stock - input.Quantity };
    store[id] = updated;
    return Results.Ok(updated);
});
app.Run();

record Product(int Id, string Name, decimal Price, int Stock);
record ProductInput(string Name, decimal Price, int Stock);
record SellInput(int Quantity);
