@echo off
setlocal
pushd "%~dp0"
dotnet build LearningPlatform.sln --nologo -m:1
if errorlevel 1 goto failed
dotnet run --project LearningPlatform.Checks
if errorlevel 1 goto failed
echo All checks passed.
pause
popd
exit /b 0
:failed
echo Check failed. See the message above.
pause
popd
exit /b 1
