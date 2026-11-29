using System.Net.Http.Json;

using GestaoAcademica.Application.Alunos;
using GestaoAcademica.Application.Matriculas;
using GestaoAcademica.Application.Turmas;

namespace GestaoAcademica.IntegrationTests.Infra;

// Atalhos para preparar dados nos testes. Cada método faz uma chamada HTTP real à API.
// Os valores aleatórios garantem que um teste nunca colida com os dados de outro.
public static class ApiClientExtensions
{
    // Gera 8 caracteres aleatórios, ex.: "a3f9c1d2"
    private static string Sufixo() => Guid.NewGuid().ToString("N")[..8];

    public static async Task<AlunoResponse> CriarAlunoAsync(this HttpClient client, string nome = "Aluno Teste")
    {
        var sufixo = Sufixo();
        var response = await client.PostAsJsonAsync("/api/alunos", new
        {
            nome,
            email = $"aluno{sufixo}@teste.com",
            ra = $"RA{sufixo}",
            dataNascimento = "2004-05-10"
        });

        // Se não for 2xx, o teste falha aqui com uma mensagem clara
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AlunoResponse>(JsonOptions.Padrao))!;
    }

    public static async Task<TurmaResponse> CriarTurmaAsync(this HttpClient client, int vagas = 30)
    {
        var response = await client.PostAsJsonAsync("/api/turmas", new
        {
            codigo = $"T{Sufixo()}",
            disciplina = "Disciplina de Teste",
            semestre = "2026.2",
            vagas
        });

        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TurmaResponse>(JsonOptions.Padrao))!;
    }

    // Devolve a resposta HTTP inteira, porque alguns testes querem conferir o erro (422)
    public static Task<HttpResponseMessage> MatricularAsync(this HttpClient client, Guid alunoId, Guid turmaId) =>
        client.PostAsJsonAsync("/api/matriculas", new { alunoId, turmaId });

    public static async Task<MatriculaResponse> MatricularComSucessoAsync(this HttpClient client, Guid alunoId, Guid turmaId)
    {
        var response = await client.MatricularAsync(alunoId, turmaId);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<MatriculaResponse>(JsonOptions.Padrao))!;
    }

    public static async Task LancarNotaAsync(this HttpClient client, Guid matriculaId, string avaliacao, decimal valor, decimal peso)
    {
        var response = await client.PostAsJsonAsync($"/api/matriculas/{matriculaId}/notas", new { avaliacao, valor, peso });
        response.EnsureSuccessStatusCode();
    }
}