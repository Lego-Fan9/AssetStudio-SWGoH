param(
    [switch]$InstallFBX,
    [string]$OutputDir = "../publish"
)

function Check-FBX {
    if ($InstallFBX) {
        Set-ExecutionPolicy Bypass -Scope Process -Force
        & "./setupfbx.ps1"
    }

    $fbxLibLocation = "C:\Program Files\Autodesk\FBX\FBX SDK\2020.2.1\lib\vs2019\x64\release\libfbxsdk.dll"
    $fbxPdbLocation = "C:\Program Files\Autodesk\FBX\FBX SDK\2020.2.1\lib\vs2019\x64\release\libfbxsdk.pdb"
    $missing = @()

    if (-Not (Test-Path $fbxLibLocation)) {
        $missing += "lib"
    }

    if (-Not (Test-Path $fbxPdbLocation)) {
        $missing += "pdb"
    }

    if ($missing.Count -eq 0) {
        return
    }

    Write-Host @"
*
*
* Important information below please read!
*
*
"@

    if ($missing.Count -eq 2) {
        Write-Host "You are missing the FBX SDK. You need the FBX SDK and it's PDBs, both version 2020.2.1"
    } else {
        if ($missing[0] -eq "lib") {
            Write-Host "You are missing the FBX SDK. You will need to install version 2020.2.1."
        } else {
            Write-Host "You are missing the FBX SDK's PDBs. You will need to install version 2020.2.1."
        }
    }

    Write-Host "To automatically install, run setupfbx.ps1, pass the -InstallFBX flag to this script, or use the directions below."

    foreach ($entry in $missing) {
        switch ($entry) {
            "lib"  { 
                Write-Host "To install the SDK download and run the executable from this link:"
                Write-Host "https://damassets.autodesk.net/content/dam/autodesk/www/adn/fbx/2020-2-1/fbx202021_fbxsdk_vs2019_win.exe"
            }
            "pdb" {
                Write-Host "To install the PDBs download and run the executable from this link:"
                Write-Host "https://damassets.autodesk.net/content/dam/autodesk/www/adn/fbx/2020-2-1/fbx202021_fbxsdk_vs2019_pdbs.exe"
            }
        }
    }

    Write-Host @"
*
*
* Important information above please read! Your build failed!
*
*
"@

    exit 1
}

function Check-MSBuild {
    $vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    $msBuildPath = & $vswhere -latest -requires Microsoft.Component.MSBuild -find "**\MSBuild\**\Bin\MSBuild.exe"

    if (-Not (Test-Path $msBuildPath)) {
        Write-Error "MSBuild not found! Please install Visual Studio."
    } else {
        Write-Host "Found MSBuild at $msBuildPath"
    }

    return $msBuildPath
}

function Main {
    Check-FBX
    $msBuildPath = Check-MSBuild

    # Build
    Write-Host "Restoring..."
    dotnet restore "AssetStudio.sln"

    Write-Host "Building..."
    & $msBuildPath "AssetStudio.sln" /p:Configuration=Release /verbosity:minimal

    & $msBuildPath "AssetStudio.sln" `
        /t:AssetStudioGUI:publish `
        /t:restore `
        /p:Configuration=Release `
        /p:TargetFramework=net8.0-windows `
        /p:SelfContained=false `
        /p:PublishDir="$OutputDir" `
        /verbosity:minimal

    Write-Host "Build complete!"

    $publishPath
    if ([System.IO.Path]::IsPathRooted($OutputDir)) {
        $publishPath = Resolve-Path $OutputDir
    } else {
        $publishPath = Resolve-Path "AssetStudioGUI\$OutputDir"
    }
    Write-Host "File was written to $publishPath\AssetStudioModGUI-SWGoH.exe"
}

if (-Not $IsWindows) {
    Write-Error "This build script (and project) only works on windows"
}

Main