using DockerTest.Model;
using FluentValidation;
using MediatR;

namespace DockerTest.Features.Commands
{
    public record CreateAccountCommand(string firstname, string lastname, string email) : IRequest<AccountResponseModel>;
    
    public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
    {
        public CreateAccountCommandValidator()
        {
            RuleFor(x => x.firstname).NotEmpty();
            RuleFor(x => x.lastname).NotEmpty();
            RuleFor(x => x.email).NotEmpty();
        }
    }
}
