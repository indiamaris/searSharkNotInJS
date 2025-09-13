# Use the official ASP.NET Core runtime as base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Use the SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["DogApi.csproj", "."]
RUN dotnet restore "./DogApi.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "DogApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DogApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DogApi.dll"]
