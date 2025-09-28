using DockerTest.Context;
using DockerTest.Model;
using Mapster;
using MediatR;

namespace DockerTest.Features.Commands
{
    public class ChangeAccountDetailsCommandHandler(ApplicationDbContext dbContext) : IRequestHandler<ChangeAccountDetailsCommand, AccountResponseModel>
    {
        public async Task<AccountResponseModel> Handle(ChangeAccountDetailsCommand request, CancellationToken cancellationToken)
        {
            Account account = await dbContext.Set<Account>().FindAsync(request.accountId, cancellationToken);

            account.Firstname = request.newFirstname;
            account.Lastname = request.newLastname;
            account.Email = request.newEmail;

            await dbContext.SaveChangesAsync(cancellationToken);

            return account.Adapt<AccountResponseModel>();
        }
    }
}
