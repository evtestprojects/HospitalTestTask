FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src
COPY Hospital.Seeder/Hospital.Seeder.csproj Hospital.Seeder/
RUN dotnet restore Hospital.Seeder/Hospital.Seeder.csproj
COPY . .
WORKDIR /src/Hospital.Seeder
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime:6.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV API_BASE_URL=http://api
ENTRYPOINT ["dotnet", "Hospital.Seeder.dll"]