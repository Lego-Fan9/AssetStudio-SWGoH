using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AssetStudioGUI.Components;

public class BundleLoader
{
    private ManifestLoader manifestLoader;

    private static readonly HttpClient _client = new HttpClient();

    public BundleLoader(ManifestLoader _manifestLoader)
    {
        manifestLoader = _manifestLoader;
    }

    public async Task<TempFolder> GetAssetFolder(string bundleName)
    {
        if (!manifestLoader.ValidBundles.Contains(bundleName))
        {
            throw new Exception($"Tried to load a non-exisitent bundle: {bundleName}");
        }

        var tempFolder = new TempFolder(Path.Combine(Path.GetTempPath(), "UABEA-SWGoH"));
        await GetAsset(bundleName, tempFolder.Folder);

        return tempFolder;
    }

    private async Task<int> GetAsset(string bundleName, string outputPath)
    {
        string url = $"https://eaassets-a.akamaihd.net/assetssw.capitalgames.com/PROD/{manifestLoader.AssetVersion}/Windows/ETC/{bundleName}.bundle";
        using var stream = await _client.GetStreamAsync(url);

        var filePath = Path.Combine(outputPath, $"{bundleName}.bundle");
        await using var file = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);

        await stream.CopyToAsync(file);

        return 0;
    }
}