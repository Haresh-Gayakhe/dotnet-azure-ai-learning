using ExpenseTracker.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Register controller services
builder.Services.AddControllers();

// Register expense service
builder.Services.AddSingleton<IExpenseService, ExpenseService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

//app.UseAuthorization();

// Map controller endpoints
app.MapControllers();

// Start the application
app.Run();
