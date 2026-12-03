using System.Net;

namespace PolicyDesk.Exception.Exception;

public class UnauthorizedException(string message) : PolicyDeskException(message)
{
    public override HttpStatusCode GetStatusCode()
    {
        return HttpStatusCode.Unauthorized;
    }

    public override List<string> GetErrorMessages()
    {
        return [Message];
    }
}
