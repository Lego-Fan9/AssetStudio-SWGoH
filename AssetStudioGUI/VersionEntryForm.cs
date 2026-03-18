using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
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
    }
}
