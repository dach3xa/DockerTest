using DockerTest.Features.Commands;
using DockerTest.Features.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DockerTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController(IMediator Mediator) : ControllerBase 
    {
        [HttpPost("create")]
        public async Task<IActionResult> CreateAccount([FromBody] CreateAccountCommand createAccount, CancellationToken cancellationToken)
        {
            var accountResponse = await Mediator.Send(createAccount, cancellationToken);
            return Ok(accountResponse);
        }

        [HttpPut("change-details")]
        public async Task<IActionResult> ChangeAccountDetailsCommand([FromBody] ChangeAccountDetailsCommand changeAccountDetails, CancellationToken cancellationToken)
        {
            var accountResponse = await Mediator.Send(changeAccountDetails, cancellationToken);
            return Ok(accountResponse);
        }


        [HttpGet("get/{accountId}")]
        public async Task<IActionResult> GetAccountQuery(int accountId, CancellationToken cancellationToken)
        {
            var accountResponse = await Mediator.Send(new GetAccountQuery(accountId), cancellationToken);
            return Ok(accountResponse);
        }
    }
}
