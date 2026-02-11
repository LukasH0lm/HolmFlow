using Microsoft.EntityFrameworkCore; // <--- ADD THIS
using OrderService.Data; // <--- ADD THIS

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// This reads the ConnectionString from the environment (we will set this in Docker)
builder.Services.AddDbContext<OrderContext>(options => // <--- ADD THIS BLOCK
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// AUTOMATIC MIGRATION (The "Code First" Magic)
// This creates the database automatically when the app starts.
// Great for development, dangerous for production!
using (var scope = app.Services.CreateScope()) // <--- ADD THIS BLOCK
{
    var db = scope.ServiceProvider.GetRequiredService<OrderContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
