var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseReDoc(c =>
{
    c.DocumentTitle = "Redoc Demo API Documentation";
    c.SpecUrl = "/swagger/v1/swagger.json";
    c.RoutePrefix = "docs"; // Set the route prefix for Redoc
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
