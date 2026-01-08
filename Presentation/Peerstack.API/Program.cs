
using Peerstack.API.Configurations;
using Peerstack.API.Extensions;
using Peerstack.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAllApplicationServices(builder.Configuration);

var app = builder.Build();

//await app.SeedApplicationDataAsync();

app.UseAllApplicationMiddlewares(app.Environment);

app.MapControllers();
//app.ApplyMigrations();
app.UseMiddleware<CurrentUserMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();

await app.SeedDatabaseAsync();

app.Run();
