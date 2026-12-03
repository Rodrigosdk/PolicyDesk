using Moq;
using PolicyDesk.Domain.Security.Tokens;

namespace CommonTestUtilities.Security;

public static class AccessTokenGeneratorBuilder
{
    public static string TokenFor(Guid userId) => $"token-{userId}";

    public static IAccessTokenGenerator Build()
    {
        var mock = new Mock<IAccessTokenGenerator>();
        mock.Setup(generator => generator.Generate(It.IsAny<Guid>()))
            .Returns((Guid userId) => TokenFor(userId));
        return mock.Object;
    }
}
