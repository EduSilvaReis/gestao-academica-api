using System.Net;
using System.Net.Http.Json;

using GestaoAcademica.Application.Relatorios;
using GestaoAcademica.Application.Turmas;
using GestaoAcademica.IntegrationTests.Infra;

namespace GestaoAcademica.IntegrationTests;

[Collection(ApiCollection.Nome)]
public sealed class FluxoAcademicoTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task FluxoCompleto_MatriculaNotasERelatorio_DeveCalcularDesempenhoDaTurma()
    {
        // Arrange: uma turma com três alunos matriculados
        var turma = await _client.CriarTurmaAsync(vagas: 3);
        var aprovado = await _client.CriarAlunoAsync("Aluno Aprovado");
        var emRisco = await _client.CriarAlunoAsync("Aluno Em Risco");
        var semNota = await _client.CriarAlunoAsync("Aluno Sem Nota");

        var matAprovado = await _client.MatricularComSucessoAsync(aprovado.Id, turma.Id);
        var matEmRisco = await _client.MatricularComSucessoAsync(emRisco.Id, turma.Id);
        await _client.MatricularComSucessoAsync(semNota.Id, turma.Id);

        // Notas: aprovado fica com 8,5; em risco fica com 4; o terceiro não recebe nota
        await _client.LancarNotaAsync(matAprovado.Id, "P1", 8m, 1m);
        await _client.LancarNotaAsync(matAprovado.Id, "P2", 9m, 1m);
        await _client.LancarNotaAsync(matEmRisco.Id, "P1", 4m, 1m);

        // Act: pede o relatório
        var relatorio = await _client.GetFromJsonAsync<DesempenhoTurmaResponse>(
            $"/api/relatorios/turmas/{turma.Id}/desempenho", JsonOptions.Padrao);

        // Assert
        Assert.NotNull(relatorio);
        Assert.Equal(3, relatorio.TotalAlunos);
        Assert.Equal(1, relatorio.AlunosSemNotas);
        Assert.Equal(1, relatorio.Aprovados);
        Assert.Equal(6.25m, relatorio.MediaTurma);   // (8,5 + 4) / 2

        var risco = Assert.Single(relatorio.AlunosEmRisco);   // exatamente um aluno em risco
        Assert.Equal(emRisco.Id, risco.AlunoId);
        Assert.Equal(4m, risco.Media);
    }

    [Fact]
    public async Task Matricular_TurmaSemVagas_DeveRetornar422()
    {
        var turma = await _client.CriarTurmaAsync(vagas: 1);
        var primeiro = await _client.CriarAlunoAsync();
        var segundo = await _client.CriarAlunoAsync();

        await _client.MatricularComSucessoAsync(primeiro.Id, turma.Id);
        var response = await _client.MatricularAsync(segundo.Id, turma.Id);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    // Este teste só existe aqui, e não nos testes unitários, porque depende do
    // índice único FILTRADO do banco ([Status] = 1). Um banco em memória não o reproduziria.
    [Fact]
    public async Task Rematricular_AposCancelamento_DeveRetornar201ELiberarVaga()
    {
        var turma = await _client.CriarTurmaAsync(vagas: 1);
        var aluno = await _client.CriarAlunoAsync();

        var matricula = await _client.MatricularComSucessoAsync(aluno.Id, turma.Id);
        var cancelamento = await _client.DeleteAsync($"/api/matriculas/{matricula.Id}");
        var rematricula = await _client.MatricularAsync(aluno.Id, turma.Id);

        Assert.Equal(HttpStatusCode.NoContent, cancelamento.StatusCode);
        Assert.Equal(HttpStatusCode.Created, rematricula.StatusCode);

        // A turma de 1 vaga deve estar cheia de novo, com a nova matrícula
        var turmaAtual = await _client.GetFromJsonAsync<TurmaResponse>($"/api/turmas/{turma.Id}", JsonOptions.Padrao);
        Assert.Equal(0, turmaAtual!.VagasDisponiveis);
    }
}