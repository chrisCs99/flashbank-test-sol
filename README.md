# FlashBank Core
Sistema para solucionar la problematica de la prueba.

## Requisitos

- Docker Desktop
- .NET 10 SDK
- `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`

## Levantar la infraestructura

```bash
docker compose up -d
```

Esto levanta:
- **PostgreSQL 16** en `:5432` con `accounts_db` y `transactions_db`
- **RabbitMQ 3** en `:5672` — management UI en `http://localhost:15672` (guest/guest)
- **Redis 7** en `:6379`

## Ejecutar los servicios

En dos terminales separadas:

```bash
# Terminal 1 — TransactionService
dotnet run --project src/FlashBank.TransactionService
# Escucha en http://localhost:5001

# Terminal 2 — AccountService
dotnet run --project src/FlashBank.AccountService
# Escucha en http://localhost:5002
```

Las migraciones de EF Core se aplican automáticamente al arrancar cada servicio.
