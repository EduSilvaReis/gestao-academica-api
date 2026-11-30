using System.Net;

using GestaoAcademica.IntegrationTests.Infra;

namespace GestaoAcademica.IntegrationTests;

[Collection(ApiCollection.Nome)]
public sealed class HealthTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Health_ComBancoDisponivel_DeveRetornar200Healthy()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}