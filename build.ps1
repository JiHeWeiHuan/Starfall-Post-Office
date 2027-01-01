param([switch]$Test, [switch]$WindowTest)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (!(Test-Path $compiler)) { $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
    $files = (Get-ChildItem src -Filter *.cs).FullName
    $resources = @('/resource:assets/pet.png,pet.png','/resource:assets/Mio.png,Mio.png','/resource:assets/Yuki.png,Yuki.png')
    New-Item -ItemType Directory out -Force | Out-Null
    function Compile([string[]]$Options) {
        & $compiler /nologo /codepage:65001 /optimize+ @Options
        if ($LASTEXITCODE) { throw "Compiler failed with code $LASTEXITCODE" }
    }
    Compile (@('/target:winexe','/out:out\Yaya.exe') + $resources + $files)
    if ($Test) {
        Compile (@('/main:TestLines','/out:out\QuoteTest.exe','tests\QuoteTest.cs') + $resources + $files)
        & .\out\QuoteTest.exe
        if ($LASTEXITCODE) { throw 'Quote tests failed' }
    }
    if ($WindowTest) {
        Compile @('/target:winexe','/out:out\Dummy.exe','tests\Dummy.cs')
        foreach ($pair in @('ReactionTest ReactionTest','LifeTest TestLife','EdgeTest TestEdge')) {
            $name, $entry = $pair.Split(' ')
            Compile (@("/main:$entry","/out:out\$name.exe","tests\$name.cs") + $resources + $files)
            $run = New-Item -ItemType Directory (Join-Path 'out' ([guid]::NewGuid().ToString()))
            Push-Location $run.FullName
            $dummy = $null
            try {
                if ($name -ne 'ReactionTest') {
                    $dummy = Start-Process ..\Dummy.exe -PassThru
                    Start-Sleep -Milliseconds 600
                }
                & "..\$name.exe"
                if ($LASTEXITCODE) { throw "$name failed" }
            } finally {
                if ($dummy -and !$dummy.HasExited) { $dummy.Kill() }
                Pop-Location
            }
        }
    }
} finally { Pop-Location }
