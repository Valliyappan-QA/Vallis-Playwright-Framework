Write-Host " Setting up Playwright Offline Environment..." -ForegroundColor Cyan

# Get project root path
$projectRoot = Split-Path -Parent $MyInvocation.MyCommand.Path

# Define browser path
$browserPath = Join-Path $projectRoot "Browsers\ms-playwright"

# Check if browsers exist
if (!(Test-Path $browserPath)) {
    Write-Host " ERROR: Browsers folder not found!" -ForegroundColor Red
    Write-Host "Expected location:" -ForegroundColor Yellow
    Write-Host "$browserPath"
    Write-Host "`n Make sure you copied:" -ForegroundColor Yellow
    Write-Host "Browsers\ms-playwright\chromium-1223\" -ForegroundColor Yellow
    exit 1
}

# Set environment variables (User level)
[System.Environment]::SetEnvironmentVariable("PLAYWRIGHT_BROWSERS_PATH", $browserPath, "User")
[System.Environment]::SetEnvironmentVariable("PLAYWRIGHT_SKIP_BROWSER_DOWNLOAD", "1", "User")

Write-Host "`n PLAYWRIGHT_BROWSERS_PATH set to:" -ForegroundColor Green
Write-Host $browserPath

Write-Host "`n Browser download disabled (Offline Mode ON)" -ForegroundColor Green

Write-Host "`n Setup completed successfully!" -ForegroundColor Cyan
Write-Host " You can now run your Playwright tests "