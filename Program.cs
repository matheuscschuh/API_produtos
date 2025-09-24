using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source = app.db"));


var app = builder.Build();
app.MapGet("/produtos", (AppDbContext db) =>
{
    var produtos = db.Produtos.ToList();
    return Results.Ok(produtos);

});

app.MapGet("/produtos/{id}", (int id, AppDbContext db) =>
{
    var produto = db.Produtos.Find(id);
    return produto != null ? Results.Ok(produto) : Results.NotFound();
});

app.MapPost("/produtos/", (Produto produto, AppDbContext db) =>
{
    db.Produtos.Add(produto);

    db.SaveChanges();

    return Results.Created($"/produtos/{produto.Id}", produto);
});

app.MapDelete("/produtos/{id}", (AppDbContext db, int id) =>
{
    var produtos = db.Produtos.Find(id);

    if (produtos == null) return Results.NotFound();

    db.Produtos.Remove(produtos);

    db.SaveChanges();

    return Results.NoContent();
});

app.MapPut("/produtos/{id}", (int id, Produto produto, AppDbContext db) =>
{
    if (id != produto.Id) return Results.BadRequest();
    db.Entry(produto).State = EntityState.Modified;
    db.SaveChanges();
    return Results.NoContent();

});


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.Run();


