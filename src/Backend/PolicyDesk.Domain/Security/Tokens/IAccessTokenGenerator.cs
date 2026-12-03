namespace PolicyDesk.Domain.Security.Tokens;

public interface IAccessTokenGenerator
{
    string Generate(Guid userId);
}
