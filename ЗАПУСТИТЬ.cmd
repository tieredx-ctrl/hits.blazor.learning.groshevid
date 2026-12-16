@echo off
setlocal
pushd "%~dp0"
echo Learning Platform - Track 3
echo Open http://localhost:5189 after the server starts.
echo Press Ctrl+C to stop the server.
dotnet run --project "LearningPlatform.Web\LearningPlatform.Web.csproj"
if errorlevel 1 (
  echo Startup failed. Check .NET 8 SDK and port 5189.
  pause
)
popd
endlocal
