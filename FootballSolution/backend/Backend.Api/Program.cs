using Backend.Api.Endpoints;
using Backend.Api.Services;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var mongoConnection = builder.Configuration["MongoDb:ConnectionString"];

if (string.IsNullOrWhiteSpace(mongoConnection))
{
    throw new InvalidOperationException("MongoDB connection string was not found.");
}

builder.Services.AddSingleton<IMongoClient>(new MongoClient(mongoConnection));
builder.Services.AddScoped<ITeamService, TeamService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var teamService = scope.ServiceProvider.GetRequiredService<ITeamService>();
    await teamService.SeedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Backend API v1");
    });
}

app.MapTeamEndpoints();

app.Run();