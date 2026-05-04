FROM mcr.microsoft.com/dotnet/runtime:10.0-alpine AS base

USER root

RUN apk add --no-cache \
    chromium \
    nss \
    freetype \
    harfbuzz \
    ca-certificates \
    ttf-freefont

ENV PdfEngine__ChromiumPath=/usr/bin/chromium-browser

WORKDIR /app
USER $APP_UID

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build

ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["Puppeteer.Example.csproj", "."]
RUN dotnet restore "./Puppeteer.Example.csproj"

COPY . .
RUN dotnet build "./Puppeteer.Example.csproj" -c $BUILD_CONFIGURATION -o /app/build


FROM build AS publish

ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Puppeteer.Example.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


FROM base AS final

WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "Puppeteer.Example.dll"]