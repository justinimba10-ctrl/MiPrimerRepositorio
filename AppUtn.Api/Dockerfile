FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AppUtn.Api/AppUtn.Api.csproj", "./"]
RUN dotnet restore "AppUtn.Api/AppUtn.Api.csproj"
COPY . .
RUN dotnet build "AppUtn.Api/AppUtn.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AppUtn.Api/AppUtn.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AppUtn.Api/AppUtn.Api.dll"]