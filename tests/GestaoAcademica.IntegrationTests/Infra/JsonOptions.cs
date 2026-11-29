using System.Text.Json;
using System.Text.Json.Serialization;

namespace GestaoAcademica.IntegrationTests.Infra;

// A API devolve enums como texto ("Ativa", "P1"). Para o teste ler a resposta
// e converter de volta para os tipos C#, o leitor de JSON precisa da mesma configuração.
public static class JsonOptions
{
    public static readonly JsonSerializerOptions Padrao = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
}