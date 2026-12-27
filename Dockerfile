FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

RUN apt-get update \
    && apt-get install -y --no-install-recommends clang zlib1g-dev \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /build

COPY ["src/Exporter/Exporter.csproj", "src/Exporter/"]
RUN dotnet restore "src/Exporter/Exporter.csproj" -r linux-x64

COPY . .
WORKDIR "/build/src/Exporter"
RUN dotnet publish "Exporter.csproj" \
    -c Release \
    -r linux-x64 \
    -o /app/publish

RUN rm -f /app/publish/appsettings.Development.json

FROM mcr.microsoft.com/dotnet/runtime-deps:11.0-resolute-chiseled AS final

WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["./Exporter"]