using GestaoAcademica.Infrastructure.Data;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Testcontainers.MsSql;

namespace GestaoAcademica.IntegrationTests.Infra;

// Sobe a API em memória (WebApplicationFactory) apontando para um SQL Server num container (Testcontainers).
// IAsyncLifetime: o xUnit chama InitializeAsync antes dos testes e DisposeAsync depois.
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // A imagem vai no construtor (a forma com .WithImage ficou obsoleta nas versões recentes do Testcontainers).
    // Usa a mesma imagem que você já baixou, então não faz download de novo.
    private readonly MsSqlContainer _sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
        .Build();

    // Connection string do container, apontando para um banco próprio dos testes.
    private string ConnectionString
    {
        get
        {
            // O Testcontainers devolve uma connection string para o banco "master".
            // Trocamos para um banco dedicado, que a migration vai criar.
            var builder = new SqlConnectionStringBuilder(_sql.GetConnectionString())
            {
                InitialCatalog = "GestaoAcademicaTests"
            };
            return builder.ConnectionString;
        }
    }

    // Chamado quando a API é montada. Aqui ajustamos a configuração para o ambiente de teste.
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Ambiente "Testing": a API não carrega os User Secrets (que só valem em Development).
        builder.UseEnvironment("Testing");

        // Substitui a connection string pela do container.
        builder.UseSetting("ConnectionStrings:DefaultConnection", ConnectionString);
    }

    // Antes de qualquer teste: sobe o container e cria as tabelas com a migration.
    public async Task InitializeAsync()
    {
        await _sql.StartAsync();

        // Pede um AppDbContext ao container de injeção da API e aplica as migrations.
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }

    // Depois de todos os testes: destrói o container.
    // Implementação explícita porque a WebApplicationFactory já tem um DisposeAsync com outra assinatura.
    async Task IAsyncLifetime.DisposeAsync()
    {
        await _sql.DisposeAsync();
    }
}