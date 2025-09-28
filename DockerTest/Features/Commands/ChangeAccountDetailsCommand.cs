using DockerTest.Model;
using FluentValidation;
using MediatR;

namespace DockerTest.Features.Commands
{
    public record ChangeAccountDetailsCommand(string newFirstname, string newLastname, string newEmail, int accountId) : IRequest<AccountResponseModel>;

    public class ChangeAccountDetailsCommandValidator : AbstractValidator<ChangeAccountDetailsCommand>
    {
        public ChangeAccountDetailsCommandValidator()
        {
            RuleFor(x => x.newFirstname).NotEmpty();
            RuleFor(x => x.newLastname).NotEmpty();
            RuleFor(x => x.newEmail).NotEmpty();
        }
    }
}
