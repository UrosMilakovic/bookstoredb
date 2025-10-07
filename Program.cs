using Microsoft.EntityFrameworkCore;
using BookstoreApplication.Data; // dodaj svoj namespace gde se nalazi BookstoreContext

var builder = WebApplication.CreateBuilder(args);

// 1?? Dodaj connection string iz appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2?? Registruj DbContext sa Npgsql providerom (PostgreSQL)
builder.Services.AddDbContext<BookstoreContext>(options =>
    options.UseNpgsql(connectionString));

// 3?? Dodaj kontrolere i Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4?? Konfiguriši HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
