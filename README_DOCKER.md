# Running the app in Docker

## Requirements
- Docker
- Docker Compose

## Quick start

1. Stop any running containers:
```powershell
docker-compose down
```

2. Start everything:
```powershell
docker-compose up --build
```

Or use the script:
```powershell
.\restart-docker.ps1
```

## Background mode

```powershell
docker-compose up -d --build
```

**Note**: Use `docker-compose` to start containers, not individual `docker run` commands.

## Stopping

```bash
docker-compose down
```

To delete all data too:
```bash
docker-compose down -v
```

## Connecting to the app

```bash
docker attach cookbook-app
```

Press `Ctrl+P, Ctrl+Q` to detach without stopping.

## Database connection

- Host: `localhost`
- Port: `5432`
- Database: `cookbook`
- User: `postgres`
- Password: `postgres`

The `recipes` table is created automatically on first startup.

## Environment variables

Edit `docker-compose.yml` to change:
- `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER`, `DB_PASSWORD`
