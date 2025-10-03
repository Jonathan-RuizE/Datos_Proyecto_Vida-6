# Imagen base para compilar la API
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

# Copiar el .csproj desde la subcarpeta
COPY Proyecto-main/*.csproj ./
RUN dotnet restore

# Copiar todo el código de la subcarpeta
COPY Proyecto-main/. ./
RUN dotnet publish -c Release -o out

# Imagen final para correr la API
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/out .

EXPOSE 5000
ENTRYPOINT ["dotnet", "Proyecto-main.dll"] 
