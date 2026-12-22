@echo off
set CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" (
    echo Khong tim thay csc.exe tai %CSC%
    pause
    exit /b 1
)
"%CSC%" /nologo /target:winexe /utf8output /out:FCOAudioBooster.exe Program.cs
if %errorlevel% equ 0 (
    echo Bien dich thanh cong: FCOAudioBooster.exe
) else (
    echo Bien dich that bai!
)
