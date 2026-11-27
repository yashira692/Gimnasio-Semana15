# SEMANA15 - Imagen para Render (contexto de build: raíz del repositorio)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish Gimnasio.Entrenadores/Gimnasio.Entrenadores.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
# Render enruta el tráfico HTTPS público hacia este puerto HTTP del contenedor
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Gimnasio.Entrenadores.dll"]
