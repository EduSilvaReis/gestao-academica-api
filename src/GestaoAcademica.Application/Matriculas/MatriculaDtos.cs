using System.ComponentModel.DataAnnotations;

using GestaoAcademica.Domain.Enums;

namespace GestaoAcademica.Application.Matriculas;

// O que o cliente envia para matricular
public sealed record MatricularRequest(
    [Required(ErrorMessage = "O aluno é obrigatório.")] Guid AlunoId,
    [Required(ErrorMessage = "A turma é obrigatória.")] Guid TurmaId);

// Traz os nomes de aluno e turma, obtidos na consulta, para a resposta ser útil sem chamadas extras
public sealed record MatriculaResponse(
    Guid Id,
    Guid AlunoId,
    string AlunoNome,
    Guid TurmaId,
    string TurmaCodigo,
    DateOnly DataMatricula,
    StatusMatricula Status);