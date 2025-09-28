using DockerTest.Context;
using DockerTest.Exceptions;
using DockerTest.Model;
using Mapster;
using MediatR;

namespace DockerTest.Features.Queries
{
    public class GetAccountQueryHandler(ApplicationDbContext dbContext) : IRequestHandler<GetAccountQuery, AccountResponseModel>
    {
        public async Task<AccountResponseModel> Handle(GetAccountQuery request, CancellationToken cancellationToken)
        {
            var account = await dbContext.Set<Account>().FindAsync(request.accountId, cancellationToken);
            if(account == null)
            {
                throw new NotFoundException("account not found!");
            }

            return account.Adapt<AccountResponseModel>();
        }
    }
}
