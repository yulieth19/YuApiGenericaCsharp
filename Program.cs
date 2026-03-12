using YuApiGenericaCsharp.Abstractions;
using YuApiGenericaCsharp.Repositorios;
using YuApiGenericaCsharp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// registrar repositorio y servicio
builder.Services.AddScoped<IRepositorioConsultas, RepositorioConsultasSqlServer>();
builder.Services.AddScoped<ServicioConsultas>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.MapControllers();

app.Run();
