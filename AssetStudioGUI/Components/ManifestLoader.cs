using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using ProtoBuf;
using AssetStudioGUI.Models;

namespace AssetStudioGUI.Components
{
    public class ManifestLoader
    {
        public RawAssetManifest Manifest { get; private set; }
        public string AssetVersion { get; private set; }
        public List<string> ValidBundles { get; private set; }
        public ManifestLoader() 
        {
            AssetVersion = "0";
            ValidBundles = [];
        }
        public async Task<int> LoadManifest(string version)
        {
            string url = $"https://eaassets-a.akamaihd.net/assetssw.capitalgames.com/PROD/{version}/Windows/ETC/manifest.data";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var stream = await client.GetStreamAsync(url);
                    Manifest = Serializer.Deserialize<RawAssetManifest>(stream);

                    foreach (var record in Manifest.Records)
                    {
                        if (record.Name.StartsWith("audio_"))
                        {
                            continue;
                        }

                        ValidBundles.Add(record.Name);
                    }

                    AssetVersion = version;
                    return 0;
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"Failed to get Manifest!\nRequest error: {ex.Message}");

                    return 1;
                }
            }
        }
    }
}
