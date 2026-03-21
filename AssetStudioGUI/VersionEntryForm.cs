using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AssetStudioGUI
{
    public partial class VersionEntryForm : Form
    {
        public string AssetVersion { get; private set; }

        public VersionEntryForm()
        {
            InitializeComponent();

            AssetVersion = string.Empty;

            this.AcceptButton = submitAssetVersion;
        }

        private void submitAssetVersion_Click(object sender, EventArgs e)
        {
            AssetVersion = assetVersionEntryBox.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private async void btnGetVersionFromGithub_Click(object sender, EventArgs e)
        {
            var versionGetterUrl = "https://raw.githubusercontent.com/swgoh-utils/gamedata/refs/heads/main/meta.json";
            var versionResponse = await new HttpClient().SendAsync(new HttpRequestMessage(HttpMethod.Get, versionGetterUrl));
            if (versionResponse.IsSuccessStatusCode)
            {
                var metaDataShortPlain = await versionResponse.Content.ReadAsStringAsync();

                var metaDataShort = JsonConvert.DeserializeObject<MetadataShortModel>(metaDataShortPlain);
                if (metaDataShort == null || metaDataShort.Data == null)
                {
                    Console.WriteLine("Failed to get version from GitHub (parse null)");
                    return;
                }

                var assetVersion = metaDataShort.Data.AssetVersion.ToString();
                Console.WriteLine($"GitHub version fetched: {assetVersion}");

                assetVersionEntryBox.Text = assetVersion;
            }
            else
            {
                Console.WriteLine($"Failed to get version from GitHub (code: ${versionResponse.StatusCode}");
            }
        }

        public class MetadataShortModel
        {
#nullable enable
            [JsonProperty("data")]
            public MetadataData? Data { get; set; }
#nullable restore
        }

        public class MetadataData
        {
            [JsonProperty("assetVersion")]
            public int AssetVersion { get; set; }
        }
    }
}
