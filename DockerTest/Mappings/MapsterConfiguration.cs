using DockerTest.Features.Commands;
using DockerTest.Model;
using Mapster;

namespace DockerTest.Application.Mappings
{
    public static class MapsterConfiguration
    {
        public static void RegisterMaps(this IServiceCollection services)
        {
            TypeAdapterConfig<Account, AccountResponseModel>
                .NewConfig();

            TypeAdapterConfig<CreateAccountCommand, Account>
                .NewConfig()
                .Map(dest => dest.Firstname, src => src.firstname)
                .Map(dest => dest.Lastname, src => src.lastname)
                .Map(dest => dest.Email, src => src.email);
        }
    }
}
