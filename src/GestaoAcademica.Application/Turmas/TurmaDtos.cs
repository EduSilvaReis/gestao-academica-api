using System.ComponentModel.DataAnnotations;

using GestaoAcademica.Domain.Entities;

namespace GestaoAcademica.Application.Turmas;

// O que o cliente envia para criar uma turma
public sealed record CriarTurmaRequest(
    [Required(ErrorMessage = "O código é obrigatório.")]
    [MaxLength(Turma.CodigoTamanhoMaximo, ErrorMessage = "O código deve ter no máximo {1} caracteres.")]
    string Codigo,

    [Required(ErrorMessage = "A disciplina é obrigatória.")]
    [MaxLength(Turma.DisciplinaTamanhoMaximo, ErrorMessage = "A disciplina deve ter no máximo {1} caracteres.")]
    string Disciplina,

    [Required(ErrorMessage = "O semestre é obrigatório.")]
    [RegularExpression(@"^\d{4}\.[12]$", ErrorMessage = "Use o formato AAAA.1 ou AAAA.2.")]
    string Semestre,

    [Range(1, 500, ErrorMessage = "As vagas devem estar entre {1} e {2}.")]
    int Vagas);

// Só as vagas podem mudar depois de criada
public sealed record AlterarVagasRequest(
    [Range(1, 500, ErrorMessage = "As vagas devem estar entre {1} e {2}.")]
    int Vagas);

// O que a API devolve. VagasDisponiveis é calculado, não vem de coluna.
public sealed record TurmaResponse(
    Guid Id,
    string Codigo,
    string Disciplina,
    string Semestre,
    int Vagas,
    int VagasDisponiveis);