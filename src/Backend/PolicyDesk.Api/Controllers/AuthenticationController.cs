using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolicyDesk.Application.Authentication.Login;
using PolicyDesk.Communication.Requests;
using PolicyDesk.Communication.Responses;

namespace PolicyDesk.Api.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/autenticacao")]
public class AuthenticationController : ControllerBase
{
    [HttpPost("entrar")]
    [ProducesResponseType<ResponseLoginJson>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson.ContentType)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson.ContentType)]
    public async Task<ActionResult<ResponseLoginJson>> Login(
        [FromBody] RequestLoginJson request,
        [FromServices] ILoginUseCase useCase,
        CancellationToken cancellationToken)
    {
        return Ok(await useCase.ExecuteAsync(request, cancellationToken));
    }
}
