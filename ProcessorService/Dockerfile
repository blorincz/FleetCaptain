# Stage 1: Build the code
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ProcessorService/ProcessorService.csproj", "ProcessorService/"]
RUN dotnet restore "ProcessorService/ProcessorService.csproj"

COPY . .
WORKDIR "/src/ProcessorService"
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Run the app
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ProcessorService.dll"]