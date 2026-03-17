FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY *.slnx .
COPY src/boilerplate.API/*.csproj src/boilerplate.API/
COPY src/boilerplate.Core/*.csproj src/boilerplate.Core/
COPY src/boilerplate.Infrastructure/*.csproj src/boilerplate.Infrastructure/
COPY tests/boilerplate.Tests/*.csproj tests/boilerplate.Tests/

RUN dotnet restore boilerplate.slnx

COPY . .

RUN dotnet publish src/boilerplate.API -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN apt-get update && apt-get install -y libgssapi-krb5-2 && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "boilerplate.API.dll"]