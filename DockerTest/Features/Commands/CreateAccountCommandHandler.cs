using DockerTest.Context;
using DockerTest.Model;
using Mapster;
using MediatR;

namespace DockerTest.Features.Commands
{
    public class CreateAccountCommandHandler(ApplicationDbContext dbContext) : IRequestHandler<CreateAccountCommand, AccountResponseModel>
    {
        public async Task<AccountResponseModel> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            Account account = request.Adapt<Account>();
            await dbContext.Set<Account>().AddAsync(account, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            return account.Adapt<AccountResponseModel>();
        }
    }
}
