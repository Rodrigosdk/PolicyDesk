namespace PolicyDesk.Communication.Responses;

public class ResponseLoginJson
{
    public string Nome { get; set; } = string.Empty;
    public ResponseTokenJson Token { get; set; } = new();
}
