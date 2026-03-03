using LojaAPI.Domain.Repositories;
using LojaAPI.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Registrar o repositório em memória
builder.Services.AddSingleton<ICustomerRepository, CustomerRepository>();

var app = builder.Build();

app.MapControllers();

app.Run();