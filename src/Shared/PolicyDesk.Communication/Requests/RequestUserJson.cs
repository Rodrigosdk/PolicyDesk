using System.Text.Json.Serialization;
using PolicyDesk.Communication.Converters;

namespace PolicyDesk.Communication.Requests;

public class RequestUserJson
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    [JsonConverter(typeof(RawStringConverter))]
    public string Senha { get; set; } = string.Empty;
}
