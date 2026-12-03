namespace PolicyDesk.Communication.Responses;

public class ResponseRegisteredUserJson
{
    public string Nome { get; set; } = string.Empty;

    public ResponseTokenJson Token { get; set; } = new();
}

