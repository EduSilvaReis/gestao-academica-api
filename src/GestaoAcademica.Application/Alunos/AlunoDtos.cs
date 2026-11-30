using System.ComponentModel.DataAnnotations;

using GestaoAcademica.Domain.Entities;

namespace GestaoAcademica.Application.Alunos;

// O que o cliente envia para criar um aluno
public sealed record CriarAlunoRequest(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(Aluno.NomeTamanhoMaximo, ErrorMessage = "O nome deve ter no máximo {1} caracteres.")]
    string Nome,

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [MaxLength(Aluno.EmailTamanhoMaximo, ErrorMessage = "O e-mail deve ter no máximo {1} caracteres.")]
    string Email,

    [Required(ErrorMessage = "O RA é obrigatório.")]
    [MaxLength(Aluno.RATamanhoMaximo, ErrorMessage = "O RA deve ter no máximo {1} caracteres.")]
    string RA,

    [Required(ErrorMessage = "A data de nascimento é obrigatória.")]
    DateOnly DataNascimento);

// O que o cliente envia para atualizar. RA e data de nascimento identificam o aluno e não mudam.
public sealed record AtualizarAlunoRequest(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(Aluno.NomeTamanhoMaximo, ErrorMessage = "O nome deve ter no máximo {1} caracteres.")]
    string Nome,

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [MaxLength(Aluno.EmailTamanhoMaximo, ErrorMessage = "O e-mail deve ter no máximo {1} caracteres.")]
    string Email);

// O que a API devolve
public sealed record AlunoResponse(
    Guid Id,
    string Nome,
    string Email,
    string RA,
    DateOnly DataNascimento,
    bool Ativo);