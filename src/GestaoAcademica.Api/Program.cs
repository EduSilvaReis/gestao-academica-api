using System.Text.Json.Serialization;

using GestaoAcademica.Api.ErrorHandling;
using GestaoAcademica.Application;
using GestaoAcademica.Application.Relatorios;
using GestaoAcademica.Infrastructure;
using GestaoAcademica.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);



// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// AddProblemDetails: faz o ASP.NET usar o formato ProblemDetails também nos erros que ele mesmo gera (400, 404 de rota)
builder.Services.AddProblemDetails();

// Registra o nosso tratador global de exceções
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("A connection string 'DefaultConnection' não foi configurada.");

// Liga a seção "Relatorio" do appsettings.json à classe RelatorioOptions
builder.Services.Configure<RelatorioOptions>(builder.Configuration.GetSection(RelatorioOptions.Secao));

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// No Docker, a variável Database__ApplyMigrationsOnStartup=true faz a API criar/atualizar o banco ao subir.
// Fora do Docker ela não existe, então nada acontece (nos testes, quem migra é a ApiFactory).
if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

// Precisa vir primeiro, para capturar exceções de tudo o que vem depois
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Swagger UI: interface no navegador que lê o /openapi/v1.json e permite testar os endpoints
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Gestão Acadêmica API v1");
        options.RoutePrefix = "swagger";   // disponível em /swagger
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Torna a classe Program visível para o projeto de testes de integração
public partial class Program { }
