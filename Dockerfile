FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

COPY ["terrain.csproj", "./"]
RUN dotnet restore "terrain.csproj"

COPY . .
RUN dotnet build "terrain.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "terrain.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 80 443

ENTRYPOINT ["dotnet", "terrain.dll"]
