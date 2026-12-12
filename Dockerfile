FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ComfortHome.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
RUN mkdir -p /app/App_Data && chown app:app /app/App_Data
USER app
ENTRYPOINT ["dotnet","ComfortHome.dll"]