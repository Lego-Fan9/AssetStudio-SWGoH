using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AssetStudioGUI.Components;
using AssetStudioGUI.Models;

namespace AssetStudioGUI
{
    public partial class SWGoHAssetSelector : Form
    {
        public string SelectedAsset { get; private set; }

        private ManifestLoader SWGoHManifestLoader;
        private List<RawAssetManifestRecord> filteredRecords;

        public SWGoHAssetSelector(ManifestLoader manifestLoader)
        {
            InitializeComponent();

            SelectedAsset = string.Empty;
            SWGoHManifestLoader = manifestLoader;
        }

        private void SWGoHAssetSelector_Load(object sender, EventArgs e)
        {
            swgohAssetSelectorList.VirtualMode = true;
            swgohAssetSelectorList.RetrieveVirtualItem += SwgohAssetSelectorList_RetrieveVirtualItem;
        }
        private void SwgohAssetSelectorList_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
        {
            var record = filteredRecords[e.ItemIndex];
            e.Item = new ListViewItem(record.Name);
        }

        private void PopulateList(string filter = "")
        {
            if (string.IsNullOrWhiteSpace(filter))
            {
                filteredRecords = [.. SWGoHManifestLoader.Manifest.Records];
            }
            else
            {
                filteredRecords = SWGoHManifestLoader.Manifest.Records
                    .Where(r => r.Name.Contains(filter, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            swgohAssetSelectorList.VirtualListSize = filteredRecords.Count;
            swgohAssetSelectorList.Refresh();
        }

        private void swgohAssetSelectorList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (swgohAssetSelectorList.SelectedIndices.Count > 0)
            {
                int selectedIndex = swgohAssetSelectorList.SelectedIndices[0];
                SelectedAsset = filteredRecords[selectedIndex].Name;

                MessageBox.Show("You selected: " + SelectedAsset);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void searchBar_TextChanged(object sender, EventArgs e)
        {
            PopulateList(searchBar.Text);
        }
    }
}
