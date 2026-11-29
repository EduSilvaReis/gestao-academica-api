# ============================================================
# Fase 1: BUILD — usa a imagem do SDK para compilar e publicar
# ============================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia primeiro só os arquivos de projeto. Assim o "dotnet restore" fica em cache
# e só roda de novo quando algum pacote mudar, não a cada alteração de código.
COPY Directory.Build.props ./
COPY src/GestaoAcademica.Domain/GestaoAcademica.Domain.csproj                 src/GestaoAcademica.Domain/
COPY src/GestaoAcademica.Application/GestaoAcademica.Application.csproj       src/GestaoAcademica.Application/
COPY src/GestaoAcademica.Infrastructure/GestaoAcademica.Infrastructure.csproj src/GestaoAcademica.Infrastructure/
COPY src/GestaoAcademica.Api/GestaoAcademica.Api.csproj                       src/GestaoAcademica.Api/
RUN dotnet restore src/GestaoAcademica.Api/GestaoAcademica.Api.csproj

# Agora copia o código-fonte e publica a versão Release
COPY src/ src/
RUN dotnet publish src/GestaoAcademica.Api/GestaoAcademica.Api.csproj -c Release -o /app/publish --no-restore

# ============================================================
# Fase 2: RUNTIME — imagem menor, só com o necessário para rodar
# ============================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Copia apenas o resultado publicado da fase anterior (sem SDK, sem código-fonte)
COPY --from=build /app/publish .

# Roda como o usuário sem privilégios que a imagem do .NET já traz
USER $APP_UID

# A imagem do ASP.NET escuta na porta 8080 por padrão
EXPOSE 8080

ENTRYPOINT ["dotnet", "GestaoAcademica.Api.dll"]