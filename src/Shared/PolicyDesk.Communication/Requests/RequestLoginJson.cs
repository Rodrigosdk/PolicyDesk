using System.Text.Json.Serialization;
using PolicyDesk.Communication.Converters;

namespace PolicyDesk.Communication.Requests;

public class RequestLoginJson
{
    public string Email { get; set; } = string.Empty;
    [JsonConverter(typeof(RawStringConverter))]
    public string Senha { get; set; } = string.Empty;
}
