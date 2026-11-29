using System.Net;
using System.Net.Http.Json;

using GestaoAcademica.IntegrationTests.Infra;

namespace GestaoAcademica.IntegrationTests;

// [Collection]: usa a ApiFactory compartilhada (o container único)
[Collection(ApiCollection.Nome)]
public sealed class AlunosEndpointsTests(ApiFactory factory)
{
    // HttpClient que conversa direto com a API em memória
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Criar_ComDadosValidos_DeveRetornar201ComLocation()
    {
        var response = await _client.PostAsJsonAsync("/api/alunos", new
        {
            nome = "Ana Lima",
            email = $"ana{Guid.NewGuid():N}@teste.com",
            ra = $"RA{Guid.NewGuid():N}"[..20],
            dataNascimento = "2003-03-15"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        // CreatedAtAction preenche o cabeçalho Location com a URL do recurso criado
        Assert.NotNull(response.Headers.Location);
    }

    [Fact]
    public async Task Criar_ComEmailDuplicado_DeveRetornar409()
    {
        var existente = await _client.CriarAlunoAsync();

        var response = await _client.PostAsJsonAsync("/api/alunos", new
        {
            nome = "Outro Aluno",
            email = existente.Email,                 // mesmo e-mail
            ra = $"RA{Guid.NewGuid():N}"[..20],      // RA diferente
            dataNascimento = "2004-01-01"
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Criar_ComCamposInvalidos_DeveRetornar400()
    {
        var response = await _client.PostAsJsonAsync("/api/alunos", new
        {
            nome = "",
            email = "sem-arroba",
            ra = "1",
            dataNascimento = "2004-01-01"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Obter_ComIdInexistente_DeveRetornar404()
    {
        var response = await _client.GetAsync($"/api/alunos/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}