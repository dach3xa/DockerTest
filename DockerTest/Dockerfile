# 1. Use the official .NET runtime as a base image for running the app
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

# 2. Use the SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# copy the csproj directly (we're already inside DockerTest folder)
COPY ["DockerTest.csproj", "./"]
RUN dotnet restore "DockerTest.csproj"

COPY . .
RUN dotnet publish "DockerTest.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 3. Final stage: copy published app to runtime image
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DockerTest.dll"]