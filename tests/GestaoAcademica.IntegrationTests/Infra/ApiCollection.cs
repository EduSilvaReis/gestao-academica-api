namespace GestaoAcademica.IntegrationTests.Infra;

// Collection fixture: todas as classes marcadas com [Collection(ApiCollection.Nome)]
// compartilham UMA ApiFactory, ou seja, um único container de SQL Server.
[CollectionDefinition(Nome)]
public sealed class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Nome = "Api";
}