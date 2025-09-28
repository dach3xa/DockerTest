using DockerTest.Model;
using FluentValidation;
using MediatR;

namespace DockerTest.Features.Queries
{
    public record GetAccountQuery(int accountId) : IRequest<AccountResponseModel>;

    public class GetAccounQueryValidator : AbstractValidator<GetAccountQuery>
    {
        public GetAccounQueryValidator()
        {
            RuleFor(x => x.accountId).NotEmpty();
        }
    }
}
