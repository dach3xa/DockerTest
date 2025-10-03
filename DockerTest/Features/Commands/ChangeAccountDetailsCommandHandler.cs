using DockerTest.Context;
using DockerTest.Exceptions;
using DockerTest.Model;
using Mapster;
using MediatR;

namespace DockerTest.Features.Commands
{
    public class ChangeAccountDetailsCommandHandler(ApplicationDbContext dbContext) : IRequestHandler<ChangeAccountDetailsCommand, AccountResponseModel>
    {
        public async Task<AccountResponseModel> Handle(ChangeAccountDetailsCommand request, CancellationToken cancellationToken)
        {
            Account? account = await dbContext.Set<Account>().FindAsync(request.accountId, cancellationToken);
            if(account == null)
            {
                throw new NotFoundException($"account with the given id {request.accountId} was not found");
            }

            account.Firstname = request.newFirstname;
            account.Lastname = request.newLastname;
            account.Email = request.newEmail;

            await dbContext.SaveChangesAsync(cancellationToken);

            return account.Adapt<AccountResponseModel>();
        }
    }
}
