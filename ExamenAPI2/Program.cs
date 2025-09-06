using Dapper;
using ExamenAPI2.Entidades;
using ExamenAPI2.Logica;
using Microsoft.SqlServer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

var service = new FuncionEndPoint(
    "Server=localhost;User Id=sa;Password=Carlos12345;Initial Catalog=ExamenAPI;TrustServerCertificate=true;Database=ExamenAPI"

);

app.MapGet("/usuario", () => service.GetAll());
app.MapGet("/usuario/{id}", (int id) => service.Getbyid(id));
app.MapDelete("/usuario/{id}", (int id) => { service.Delete(id); return Results.Ok(); });
app.MapPost("/usuario", (Usuario usuario) => 
{
    try
    {
        service.AddUsuario(usuario);
        return Results.Ok();
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
});




// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Use(async (context, next) =>
{
    Console.WriteLine($"{DateTime.Now}: {context.Request.Method} {context.Request.Path}");
    await next();
});


app.UseHttpsRedirection();

app.Run();

