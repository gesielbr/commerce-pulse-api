# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["commerce-pulse-api.csproj", "./"]
RUN dotnet restore "commerce-pulse-api.csproj"

COPY . .
RUN dotnet publish "commerce-pulse-api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "commerce-pulse-api.dll"]