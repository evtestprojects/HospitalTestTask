FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

COPY HospitalTestTask.sln ./

COPY Hospital.Api/Hospital.Api.csproj Hospital.Api/
COPY Hospital.Application/Hospital.Application.csproj Hospital.Application/
COPY Hospital.Domain/Hospital.Domain.csproj Hospital.Domain/
COPY Hospital.Infrastructure/Hospital.Infrastructure.csproj Hospital.Infrastructure/

RUN dotnet restore Hospital.Api/Hospital.Api.csproj

COPY . .

RUN dotnet publish Hospital.Api/Hospital.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app

EXPOSE 80

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:80

ENTRYPOINT ["dotnet", "Hospital.Api.dll"]
