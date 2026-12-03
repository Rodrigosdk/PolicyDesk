using CommonTestUtilities.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using PolicyDesk.Infrastructure.Configuration;
using PolicyDesk.Infrastructure.Security.Tokens;
using Shouldly;

namespace PolicyDesk.Infrastructure.Tests.Security.Tokens;

public class JwtAccessTokenGeneratorTests
{
    [Fact(DisplayName = nameof(Deve_GerarTokenValidoComOUsuario_Quando_Gerar))]
    [Trait("Infrastructure", "JwtAccessTokenGenerator - Generate")]
    public async Task Deve_GerarTokenValidoComOUsuario_Quando_Gerar()
    {
        var options = JwtOptionsBuilder.Build();
        var userId = Guid.NewGuid();

        var accessToken = CreateGenerator(options).Generate(userId);

        var result = await ValidateAsync(accessToken, options);
        result.IsValid.ShouldBeTrue();
        result.Claims[JwtRegisteredClaimNames.Sub].ShouldBe(userId.ToString());
        result.Claims.ShouldContainKey(JwtRegisteredClaimNames.Jti);
    }

    [Fact(DisplayName = nameof(Deve_ExpirarNoPrazoConfigurado_Quando_Gerar))]
    [Trait("Infrastructure", "JwtAccessTokenGenerator - Generate")]
    public void Deve_ExpirarNoPrazoConfigurado_Quando_Gerar()
    {
        var options = JwtOptionsBuilder.Build();
        var generatedAt = DateTime.UtcNow;

        var accessToken = CreateGenerator(options).Generate(Guid.NewGuid());

        new JsonWebToken(accessToken).ValidTo.ShouldBe(generatedAt.AddMinutes(options.ExpirationMinutes), TimeSpan.FromSeconds(5));
    }

    [Fact(DisplayName = nameof(Deve_GerarTokensDiferentes_Quando_GerarDuasVezesParaOMesmoUsuario))]
    [Trait("Infrastructure", "JwtAccessTokenGenerator - Generate")]
    public void Deve_GerarTokensDiferentes_Quando_GerarDuasVezesParaOMesmoUsuario()
    {
        var generator = CreateGenerator(JwtOptionsBuilder.Build());
        var userId = Guid.NewGuid();

        var first = generator.Generate(userId);
        var second = generator.Generate(userId);

        first.ShouldNotBe(second);
    }

    [Fact(DisplayName = nameof(Deve_RecusarToken_Quando_ValidarComOutraChave))]
    [Trait("Infrastructure", "JwtAccessTokenGenerator - Generate")]
    public async Task Deve_RecusarToken_Quando_ValidarComOutraChave()
    {
        var accessToken = CreateGenerator(JwtOptionsBuilder.Build()).Generate(Guid.NewGuid());

        var result = await ValidateAsync(accessToken, JwtOptionsBuilder.Build());

        result.IsValid.ShouldBeFalse();
    }

    private static JwtAccessTokenGenerator CreateGenerator(JwtOptions options) =>
        new(Options.Create(options));

    private static Task<TokenValidationResult> ValidateAsync(string token, JwtOptions options) =>
        new JsonWebTokenHandler().ValidateTokenAsync(token, new TokenValidationParameters
        {
            ValidIssuer = options.Issuer,
            ValidAudience = options.Audience,
            IssuerSigningKey = options.CreateSigningKey()
        });
}
