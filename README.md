# NOTE: WIP
## Listed features may not be active yet!

# AssetStudio-SWGoH

**AssetStudio-SWGoH** - modified version of aelurum's [AssetStudioMod](https://github.com/aelurum/AssetStudio), adding SWGoH functionality

**Neither the repository, nor the tool, nor the author of the tool is affiliated with, sponsored, or authorized by Unity Technologies, Electronic Arts, Capital Games, Disney, or Lucasfilm**

## SWGoH Features
* Automatic Bundle Downloading
  * When running you can select `File -> SWGoH Bundle` and it will help you fetch bundles directly from CG's server.
  * This will auto resolve external dependency files as well

## Runtime Requirements

This project only works on Windows.
You can use [.NET Desktop Runtime 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) or [.NET Desktop Runtime 9.0](https://dotnet.microsoft.com/download/dotnet/9.0). 

## Build

### Requirements: 
* Visual Studio 2022 or newer
* **AssetStudioFBXNative** uses [FBX SDK 2020.2.1](https://www.autodesk.com/developer-network/platform-technologies/fbx-sdk-2020-2-1), which must be installed. The build script will help.
* Powershell (Version 7+ is recommeneded)

To build simply run `buildwin.ps1`

## Open source libraries used

### Texture2DDecoder
* [Ishotihadus/mikunyan](https://github.com/Ishotihadus/mikunyan)
* [BinomialLLC/crunch](https://github.com/BinomialLLC/crunch)
* [Unity-Technologies/crunch](https://github.com/Unity-Technologies/crunch/tree/unity)

### LZMA compression
* [7-zip/sdk](https://www.7-zip.org/sdk.html)

### Oodle compression
* [zao/ooz](https://github.com/zao/ooz)

### AssetStudioMod
* [aelurum/AssetStudio](https://github.com/aelurum/AssetStudio)