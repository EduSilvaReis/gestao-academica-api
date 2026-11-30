using System.Text.Json.Serialization;

using GestaoAcademica.Api.ErrorHandling;
using GestaoAcademica.Application;
using GestaoAcademica.Application.Relatorios;
using GestaoAcademica.Infrastructure;
using GestaoAcademica.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ======================================================================
// Registro de serviços (o que existe na aplicação)
// ======================================================================

// Controllers, com enums entrando e saindo do JSON pelo nome ("P1", "Ativa")
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Erros no formato ProblemDetails, tratados num lugar só
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Falha cedo se a connection string não estiver configurada
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("A connection string 'DefaultConnection' não foi configurada.");

// Camadas da aplicação
builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);

// Liga a seção "Relatorio" do appsettings.json à classe RelatorioOptions
builder.Services.Configure<RelatorioOptions>(builder.Configuration.GetSection(RelatorioOptions.Secao));

// Health check: além de responder, confere se o banco aceita conexão
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database");

// Documento OpenAPI em /openapi/v1.json
builder.Services.AddOpenApi();

var app = builder.Build();

// ======================================================================
// Inicialização
// ======================================================================

// No Docker, Database__ApplyMigrationsOnStartup=true faz a API criar/atualizar o banco ao subir.
if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

// ======================================================================
// Pipeline (a ordem em que cada requisição é processada)
// ======================================================================

// Precisa vir primeiro, para capturar exceções de tudo o que vem depois
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Gestão Acadêmica API v1");
        options.RoutePrefix = "swagger";
    });
}

// As imagens oficiais do .NET definem DOTNET_RUNNING_IN_CONTAINER=true.
// Dentro do container só há HTTP: em produção, o HTTPS fica num proxy reverso na frente da API.
if (!app.Configuration.GetValue<bool>("DOTNET_RUNNING_IN_CONTAINER"))
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

// GET /health → 200 "Healthy" se a API e o banco respondem; 503 "Unhealthy" se não
app.MapHealthChecks("/health");

app.Run();

// Torna a classe Program visível para o projeto de testes de integração
public partial class Program { }