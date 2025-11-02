
Write-Host "Stopping containers..." -ForegroundColor Yellow
docker-compose down

Write-Host "Building and starting containers..." -ForegroundColor Green
docker-compose up --build -d

Write-Host "Waiting for services to be ready..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

Write-Host "Checking container status..." -ForegroundColor Cyan
docker ps

Write-Host "`nTo attach to the application, run:" -ForegroundColor Green
Write-Host "docker attach cookbook-app" -ForegroundColor White

