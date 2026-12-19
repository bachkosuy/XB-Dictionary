Set-Location $PSScriptRoot
$f='C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
$s=(Get-ChildItem C:\Windows\Microsoft.NET\assembly\GAC_MSIL\System.Speech -Recurse -Filter System.Speech.dll)[0].FullName
& "$f\csc.exe" /nologo /r:System.Web.Extensions.dll /target:winexe /platform:x64 /out:XB.exe /r:"$s" /r:"$f\WPF\WindowsBase.dll" /r:"$f\WPF\UIAutomationClient.dll" /r:"$f\WPF\UIAutomationTypes.dll" XB.cs

