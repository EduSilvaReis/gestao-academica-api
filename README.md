# Gestão Acadêmica API

[![CI](https://github.com/EduSilvaReis/gestao-academica-api/actions/workflows/ci.yml/badge.svg)](https://github.com/EduSilvaReis/gestao-academica-api/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)
![SQL Server 2022](https://img.shields.io/badge/SQL%20Server-2022-CC2927)
![Docker](https://img.shields.io/badge/Docker-compose-2496ED)

API REST para gestão acadêmica: alunos, turmas, matrículas, notas e um relatório de desempenho por turma que aponta os alunos em risco de reprovação. Construída em ASP.NET Core com EF Core e SQL Server, testada com testes unitários e de integração contra um banco real, e empacotada em Docker com CI no GitHub Actions.

![Swagger da API](docs/images/swagger.png)

## Sumário

- [O problema](#o-problema)
- [A solução](#a-solução)
- [Como rodar](#como-rodar)
- [Endpoints](#endpoints)
- [Arquitetura](#arquitetura)
- [Decisões técnicas](#decisões-técnicas)
- [Testes](#testes)
- [Estrutura do projeto](#estrutura-do-projeto)
- [Próximos passos](#próximos-passos)

## O problema

Em sistemas de gestão educacional, a coordenação precisa saber, durante o semestre, quais alunos estão abaixo da média para agir antes da reprovação. Para isso, as regras do dia a dia precisam ser confiáveis: uma turma não pode passar do limite de vagas, um aluno não pode ter duas matrículas ativas na mesma turma, e uma nota não pode ser lançada fora do intervalo ou em uma matrícula cancelada.

## A solução

| Funcionalidade | Regras garantidas |
|---|---|
| Cadastro de alunos | E-mail e RA únicos, dados validados, desativação em vez de exclusão |
| Turmas | Código único por semestre, controle de vagas disponíveis |
| Matrículas | Respeita o limite de vagas, impede duplicidade, permite rematrícula após cancelamento |
| Notas | Valor de 0 a 10 com até duas casas, peso por avaliação, uma nota por avaliação (P1, P2, Trabalho) |
| Boletim | Notas da matrícula e média ponderada |
| Relatório de desempenho | Média da turma, aprovados, alunos sem nota e alunos em risco, com nota mínima configurável |

Exemplo do relatório (`GET /api/relatorios/turmas/{id}/desempenho`):

```json
{
  "turmaId": "01a1e66f-613d-752d-a397-b9e5920f7aa4",
  "codigo": "ES101",
  "disciplina": "Engenharia de Software",
  "semestre": "2026.2",
  "mediaMinimaAprovacao": 6.0,
  "totalAlunos": 2,
  "alunosSemNotas": 0,
  "mediaTurma": 6.42,
  "aprovados": 1,
  "alunosEmRisco": [
    { "alunoId": "01a1e674-99f5-7c73-a65e-240fabbcdda5", "nome": "Eduardo", "media": 4.0 }
  ]
}
```

## Como rodar

### Com Docker (recomendado)

Pré-requisitos: [Docker](https://www.docker.com/) e Git. Não é preciso instalar o .NET nem o SQL Server.

```bash
git clone https://github.com/EduSilvaReis/gestao-academica-api.git
cd gestao-academica-api

# Crie o arquivo de configuração a partir do modelo (defina uma senha forte, se quiser)
cp .env.example .env            # PowerShell: Copy-Item .env.example .env

docker compose up -d --build
```

Na primeira execução, o Docker baixa as imagens e compila o projeto, o que leva alguns minutos. O banco é criado automaticamente.

| Endereço | O que é |
|---|---|
| http://localhost:8080/swagger | Documentação interativa (Swagger UI) |
| http://localhost:8080/health | Verificação de saúde da API e do banco |

Para parar: `docker compose down`. Os dados ficam preservados em um volume.

### Sem Docker para a API (desenvolvimento)

Pré-requisitos: .NET 10 SDK e Docker (para o banco).

```bash
docker compose up -d sqlserver
dotnet tool restore

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1434;Database=GestaoAcademica;User Id=sa;Password=<SENHA_DO_.ENV>;TrustServerCertificate=True" --project src/GestaoAcademica.Api

dotnet ef database update --project src/GestaoAcademica.Infrastructure --startup-project src/GestaoAcademica.Api
dotnet run --project src/GestaoAcademica.Api
```

A API fica disponível no endereço exibido no terminal (por padrão, http://localhost:5050/swagger).

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/alunos?page=1&pageSize=10` | Lista alunos com paginação |
| GET | `/api/alunos/{id}` | Obtém um aluno |
| POST | `/api/alunos` | Cadastra um aluno |
| PUT | `/api/alunos/{id}` | Atualiza nome e e-mail |
| DELETE | `/api/alunos/{id}` | Desativa o aluno (o histórico é preservado) |
| POST | `/api/alunos/{id}/ativar` | Reativa o aluno |
| GET | `/api/turmas` | Lista turmas com vagas disponíveis |
| GET | `/api/turmas/{id}` | Obtém uma turma |
| POST | `/api/turmas` | Cria uma turma |
| PATCH | `/api/turmas/{id}/vagas` | Altera a quantidade de vagas |
| GET | `/api/matriculas?turmaId={id}` | Lista as matrículas de uma turma |
| GET | `/api/matriculas/{id}` | Obtém uma matrícula |
| POST | `/api/matriculas` | Matricula um aluno em uma turma |
| DELETE | `/api/matriculas/{id}` | Cancela a matrícula e libera a vaga |
| GET | `/api/matriculas/{id}/notas` | Boletim: notas e média ponderada |
| POST | `/api/matriculas/{id}/notas` | Lança uma nota |
| PUT | `/api/matriculas/{id}/notas/{avaliacao}` | Corrige uma nota |
| GET | `/api/relatorios/turmas/{id}/desempenho` | Relatório de desempenho da turma |
| GET | `/health` | Saúde da API e do banco |

### Respostas de erro

Todos os erros seguem o padrão **ProblemDetails (RFC 7807)**:

| Código | Quando |
|---|---|
| 400 | Formato inválido (campo obrigatório ausente, e-mail inválido, valor fora do intervalo) |
| 404 | Recurso não encontrado |
| 409 | Conflito com dados existentes (e-mail, RA ou turma duplicados) |
| 422 | Regra de negócio violada (turma sem vagas, aluno já matriculado, matrícula cancelada) |

```json
{
  "title": "Regra de negócio violada",
  "status": 422,
  "detail": "A turma não possui vagas disponíveis.",
  "instance": "/api/matriculas"
}
```

## Arquitetura

A solução é dividida em quatro projetos, com as dependências apontando para o domínio. O compilador garante essas fronteiras: o domínio não referencia nenhum outro projeto, então é impossível usar o EF Core nas regras de negócio, mesmo por descuido.

```mermaid
flowchart LR
    Api["<b>Api</b><br/>Controllers, Swagger,<br/>tratamento de erros"]
    App["<b>Application</b><br/>Casos de uso e DTOs<br/>define IAppDbContext"]
    Dom["<b>Domain</b><br/>Entidades e regras<br/>sem dependências"]
    Infra["<b>Infrastructure</b><br/>EF Core, mapeamentos<br/>e migrations"]
    DB[("SQL Server")]

    Api --> App
    App --> Dom
    Infra -- implementa IAppDbContext --> App
    Api -. registra na DI .-> Infra
    Infra --> DB
```

| Projeto | Responsabilidade |
|---|---|
| **Domain** | Entidades `Aluno`, `Turma`, `Matricula` e `Nota`, com as regras de negócio dentro delas |
| **Application** | Casos de uso (serviços), DTOs de entrada e saída e o contrato `IAppDbContext` |
| **Infrastructure** | `AppDbContext`, mapeamento das tabelas com Fluent API e migrations |
| **Api** | Controllers, documentação OpenAPI, tratamento global de erros e composição da aplicação |

Fluxo de uma matrícula:

```mermaid
sequenceDiagram
    participant C as Cliente
    participant API as MatriculasController
    participant S as MatriculaService
    participant T as Turma (domínio)
    participant DB as SQL Server

    C->>API: POST /api/matriculas
    API->>S: MatricularAsync(request)
    S->>DB: carrega aluno e turma com matrículas
    S->>T: turma.Matricular(aluno)
    T-->>S: valida vaga, duplicidade e aluno ativo
    S->>DB: SaveChanges (INSERT)
    API-->>C: 201 Created (ou 422 se uma regra falhar)
```

## Decisões técnicas

| Decisão | Motivo |
|---|---|
| Modelo de domínio rico | As entidades se validam: propriedades com `private set` e alterações só por métodos que aplicam as regras. Nenhuma entidade existe em estado inválido |
| Sem repositório genérico | O `DbContext` já implementa Unit of Work e Repository. Uma camada extra esconderia projeções e `AsNoTracking` sem ganho real |
| Ids `Guid` gerados no domínio (v7) | A entidade tem identidade antes de ir ao banco, o que permite testar regras como "aluno já matriculado" sem banco. A versão 7 é ordenada no tempo |
| Validação em dois níveis | Atributos nos DTOs barram o formato (400). O domínio valida as regras (422), porque pode ser usado por outros pontos de entrada além da API |
| Unicidade no serviço e no banco | O serviço verifica duplicidade para dar uma mensagem clara. Índices únicos no banco garantem a regra mesmo com requisições simultâneas |
| Índice único filtrado | Só pode existir uma matrícula **ativa** por aluno e turma. Matrículas canceladas ficam no histórico sem bloquear a rematrícula |
| Exclusão lógica | Alunos são desativados e matrículas canceladas. O histórico acadêmico nunca é apagado |
| Agregação no SQL | O relatório soma notas e pesos no banco e devolve uma linha por aluno, em vez de carregar todas as notas para a memória |
| Nota mínima configurável | Fica no `appsettings.json` (Options pattern), porque a regra de aprovação muda entre instituições |
| Testes contra SQL Server real | O provider em memória do EF não aplica índices filtrados nem `CHECK`. Os testes de integração usam Testcontainers |
| Segredos fora do repositório | Senha no `.env` (ignorado pelo Git e pelo Docker) e User Secrets no desenvolvimento |

## Testes

```bash
dotnet test
```

São 36 testes. Os de integração precisam do Docker em execução.

| Tipo | Ferramentas | O que cobrem |
|---|---|---|
| Unitários (28) | xUnit | Regras das entidades: validações, vagas, duplicidade, rematrícula, notas e média ponderada |
| Integração (8) | xUnit, `WebApplicationFactory`, Testcontainers | A API inteira por HTTP contra um SQL Server real em container: códigos de resposta, fluxo matrícula → notas → relatório, rematrícula e health check |

O GitHub Actions executa o build e todos os testes a cada push e pull request na `main`.

## Estrutura do projeto

```
gestao-academica-api/
├── .github/workflows/ci.yml          # pipeline de build e testes
├── src/
│   ├── GestaoAcademica.Domain/       # entidades, enums e regras
│   ├── GestaoAcademica.Application/  # serviços, DTOs e contratos
│   ├── GestaoAcademica.Infrastructure/  # EF Core, mapeamentos e migrations
│   └── GestaoAcademica.Api/          # controllers, tratamento de erros e Dockerfile
├── tests/
│   ├── GestaoAcademica.UnitTests/
│   └── GestaoAcademica.IntegrationTests/
├── docker-compose.yml
├── .env.example
└── GestaoAcademica.slnx
```

## Tecnologias

.NET 10 · ASP.NET Core · Entity Framework Core 10 · SQL Server 2022 · xUnit · Testcontainers · Docker · GitHub Actions · OpenAPI / Swagger UI

## Próximos passos

Itens deixados fora do escopo de propósito, com a abordagem que eu adotaria:

- **Autenticação e autorização** com JWT, separando perfis de secretaria e professor.
- **Concorrência otimista** com `rowversion` na turma, para duas matrículas simultâneas na última vaga não ultrapassarem o limite.
- **Tabela de histórico** registrando cada transição (ingresso, cancelamento, lançamento e correção de nota) com data, usuário e motivo.
- **Migrations no pipeline de deploy**, em vez de no início da aplicação.

## Autor

**Eduardo Silva Reis** · [GitHub](https://github.com/EduSilvaReis)
