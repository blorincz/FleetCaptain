# Stage 1: Build the code
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
# Copy the csproj and restore dependencies
COPY ["IngestService/IngestService.csproj", "IngestService/"]
RUN dotnet restore "IngestService/IngestService.csproj"

# Copy the rest of the source code
COPY . .
WORKDIR "/src/IngestService"
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Run the app
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "IngestService.dll"]