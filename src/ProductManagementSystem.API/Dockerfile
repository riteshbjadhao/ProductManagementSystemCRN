FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/ProductManagementSystem.API/ProductManagementSystem.API.csproj", "src/ProductManagementSystem.API/"]
COPY ["src/ProductManagementSystem.Application/ProductManagementSystem.Application.csproj", "src/ProductManagementSystem.Application/"]
COPY ["src/ProductManagementSystem.Domain/ProductManagementSystem.Domain.csproj", "src/ProductManagementSystem.Domain/"]
COPY ["src/ProductManagementSystem.Infrastructure/ProductManagementSystem.Infrastructure.csproj", "src/ProductManagementSystem.Infrastructure/"]
RUN dotnet restore "./src/ProductManagementSystem.API/ProductManagementSystem.API.csproj"
COPY . .
WORKDIR "/src/src/ProductManagementSystem.API"
RUN dotnet build "./ProductManagementSystem.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ProductManagementSystem.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProductManagementSystem.API.dll"]
