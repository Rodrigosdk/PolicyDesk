using System.Net;

namespace PolicyDesk.Exception.Exception;

public class NotFoundException(string message) : PolicyDeskException(message)
{
    public override HttpStatusCode GetStatusCode()
    {
        return HttpStatusCode.NotFound;
    }

    public override List<string> GetErrorMessages()
    {
        return [Message];
    }
}
