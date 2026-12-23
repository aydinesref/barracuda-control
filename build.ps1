param(
    [Parameter(Mandatory=$true)][string]$NsisCompiler
)
$ErrorActionPreference='Stop'
$repo=$PSScriptRoot
$src=Join-Path $repo 'src'
$dist=Join-Path $repo 'artifacts'
$publish=Join-Path $dist ('publish-'+[Guid]::NewGuid().ToString('N'))
if(-not (Test-Path -LiteralPath $NsisCompiler)){throw 'Point -NsisCompiler to makensis.exe'}
New-Item -ItemType Directory -Path $dist,$publish -Force|Out-Null
dotnet publish (Join-Path $src 'BarracudaControl.csproj') -c Release -r win-x64 --self-contained true -o $publish --nologo -p:DebugType=None -p:DebugSymbols=false
if($LASTEXITCODE -ne 0){throw 'Publish failed'}
Copy-Item -LiteralPath (Join-Path $repo 'LICENSE'),(Join-Path $repo 'THIRD_PARTY_NOTICES.txt') -Destination $publish
$licenses=Join-Path $publish 'licenses';New-Item -ItemType Directory -Path $licenses|Out-Null
Get-ChildItem -LiteralPath (Join-Path $repo 'licenses') -File|Copy-Item -Destination $licenses
$deps=Get-Content -LiteralPath (Join-Path $publish 'BarracudaControl.deps.json') -Raw|ConvertFrom-Json
$netEntry=$deps.libraries.PSObject.Properties.Name|Where-Object {$_ -match '^runtimepack\.Microsoft\.NETCore\.App\.Runtime\.win-x64/'}|Select-Object -First 1
$wpfEntry=$deps.libraries.PSObject.Properties.Name|Where-Object {$_ -match '^runtimepack\.Microsoft\.WindowsDesktop\.App\.Runtime\.win-x64/'}|Select-Object -First 1
if(-not $netEntry -or -not $wpfEntry){throw 'Runtime pack versions not found'}
$runtime=($netEntry -split '/')[-1];$desktop=($wpfEntry -split '/')[-1]
$global=(dotnet nuget locals global-packages --list) -replace '^global-packages:\s*',''
$netcore=Join-Path $global "microsoft.netcore.app.runtime.win-x64\$runtime"
$wpf=Join-Path $global "microsoft.windowsdesktop.app.runtime.win-x64\$desktop"
Copy-Item -LiteralPath (Join-Path $netcore 'LICENSE.TXT') -Destination (Join-Path $licenses 'dotnet-runtime-LICENSE.txt')
Copy-Item -LiteralPath (Join-Path $netcore 'THIRD-PARTY-NOTICES.TXT') -Destination (Join-Path $licenses 'dotnet-runtime-NOTICES.txt')
Copy-Item -LiteralPath (Join-Path $wpf 'LICENSE') -Destination (Join-Path $licenses 'dotnet-desktop-LICENSE.txt')
Copy-Item -LiteralPath (Join-Path (Split-Path $NsisCompiler) 'COPYING') -Destination (Join-Path $licenses 'NSIS-COPYING.txt')
Copy-Item -LiteralPath (Join-Path $repo 'README.tr.md') -Destination (Join-Path $publish 'Beni-Oku.md')
$manifest=Join-Path $dist 'uninstall-manifest.nsh'
$files=Get-ChildItem -LiteralPath $publish -File -Recurse
$dirs=Get-ChildItem -LiteralPath $publish -Directory -Recurse|Sort-Object {$_.FullName.Length} -Descending
$lines=@($files|ForEach-Object{'Delete "$INSTDIR\'+$_.FullName.Substring($publish.Length+1)+'"'})
$lines+=@($dirs|ForEach-Object{'RMDir "$INSTDIR\'+$_.FullName.Substring($publish.Length+1)+'"'})
[IO.File]::WriteAllLines($manifest,$lines,[Text.UTF8Encoding]::new($false))
$setup=Join-Path $dist 'BarracudaControl-2.1.0-Setup-x64.exe'
& $NsisCompiler /INPUTCHARSET UTF8 /V2 "/DPAYLOAD=$publish" "/DOUTFILE=$setup" "/DMANIFEST=$manifest" (Join-Path $repo 'installer\BarracudaControl.nsi')
if($LASTEXITCODE -ne 0){throw 'Installer creation failed'}
(Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash+'  '+[IO.Path]::GetFileName($setup)|Set-Content -LiteralPath (Join-Path $dist 'SHA256SUMS.txt') -Encoding ascii
Write-Host "Installer: $setup"
