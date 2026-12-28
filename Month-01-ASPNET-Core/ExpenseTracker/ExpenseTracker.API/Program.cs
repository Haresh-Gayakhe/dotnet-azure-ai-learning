var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Register controller services
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

//app.UseAuthorization();

// Map controller endpoints
app.MapControllers();

// Start the application
app.Run();
