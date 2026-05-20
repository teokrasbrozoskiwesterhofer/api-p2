using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options 
=> options.UseSqlite("Data Source=consultas.db"));
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/", () => "API de Consultas - Minimal API com .NET 10");

app.MapGet("/status", () => new 
{
    status = "online",
    mensagem = "API Funcionando",
    dataHora = DateTime.Now
});


app.MapGet("/cosultas", async (AppDbContext db) => 
{
    var consultas = await db.Consultas.ToListAsync();
    return Results.Ok(consultas);
});

app.MapGet("/consultas/{id:int}",  async(int id, AppDbContext db) =>
{
    var consulta = await db.Consultas.FindAsync(id);
    if(consulta == null)
        return Results.NotFound();

    return Results.Ok(produto);
} );

app.MapPost("/consulta", async (Consulta consultaReq, AppDbContext db) =>
{
   db.Consultas.Add(consultaReq);
   await db.SaveChangesAsync();
   return Results.Created($"/consultas/{consultaReq.Id}",consultaReq);
});


app.MapPut("/consultas/{id:int}", async (int id, Consulta consultaAtualizado, AppDbContext db) =>
{
    var consulta = await db.Consultas.FindAsync(id);
    if(consulta == null)
        return Results.NotFound();

    consulta.Nome = consultaAtualizado.Nome;
    Consulta.Preco = consultaAtualizado.Preco;
    consulta.Ativo = consultaAtualizado.Ativo;

    await db.SaveChangesAsync();

    return Results.Ok(consulta);
});

app.MapDelete("/consulta/{id:int}", async (int id, AppDbContext db) =>
{
    var consulta = await db.Consultas.FindAsync(id);
    if(consulta == null)
        return Results.NotFound();

    db.Consultas.Remove(consulta);
    await db.SaveChangesAsync();

    return Results.NoContent();
});


app.Run();