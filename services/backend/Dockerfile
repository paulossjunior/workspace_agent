# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy generic solution and project files
COPY services/backend/src/Api/Api.csproj ./src/Api/
COPY services/backend/src/Api.Tests/Api.Tests.csproj ./src/Api.Tests/
# Restore dependencies
RUN dotnet restore ./src/Api/Api.csproj

# Copy everything else and build
COPY services/backend/ ./
RUN dotnet publish ./src/Api/Api.csproj -c Release -o /app/out

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .

# Expose port
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "Api.dll"]
