using System.Net;

namespace PolicyDesk.Exception.Exception;

public abstract class PolicyDeskException(string message) : System.Exception(message)
{
    public abstract HttpStatusCode GetStatusCode();
    public abstract List<string> GetErrorMessages();
}
