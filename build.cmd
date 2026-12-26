@echo off
setlocal
pushd "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
"%CSC%" /nologo /optimize+ /target:winexe /platform:anycpu /win32icon:ZhuyinToggle.ico /out:ZhuyinToggle.exe ZhuyinToggle.cs Notice.cs
set "result=%errorlevel%"
popd
exit /b %result%
