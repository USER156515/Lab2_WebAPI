FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Lab2Api/Lab2Api.csproj Lab2Api/
COPY Lab2Api.Core/Lab2Api.Core.csproj Lab2Api.Core/
COPY Lab2Api.Infrastructure/Lab2Api.Infrastructure.csproj Lab2Api.Infrastructure/
RUN dotnet restore Lab2Api/Lab2Api.csproj

COPY . .
RUN dotnet publish Lab2Api/Lab2Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Lab2Api.dll"]