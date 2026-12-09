using MongoDB.Driver;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var mongoUri = builder.Configuration["MongoDBURI"];

builder.Services.AddSingleton<IMongoClient>(m => new MongoClient(mongoUri));
builder.Services.AddSingleton<IMongoDatabase>(d =>
{
    var client = d.GetRequiredService<IMongoClient>();
    var db = builder.Configuration["Database"];

    return client.GetDatabase(db);
});

var specificCORS = "_capTaskSpecificCORS";

builder.Services.AddCors(op =>
{
    op.AddPolicy(name: specificCORS,
        policy =>
        {
            policy.WithOrigins("https://localhost:3001")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });

    op.AddPolicy(name: "fssfsf", p =>
    {

    });
});

builder.Services.AddSwaggerGen(op =>
{
    op.SwaggerDoc("V1", new OpenApiInfo
    {
        Title = "CapTask",
        Version = "V1"
    });

    op.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name ="Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapSwagger();
    app.MapSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(specificCORS);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
