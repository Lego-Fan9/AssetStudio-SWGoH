namespace AssetStudioGUI
{
    partial class SWGoHAssetSelector
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SWGoHAssetSelector));
            swgohAssetSelectorList = new System.Windows.Forms.ListView();
            assetSelectorColumn1 = new System.Windows.Forms.ColumnHeader();
            searchBar = new System.Windows.Forms.TextBox();
            SuspendLayout();
            // 
            // swgohAssetSelectorList
            // 
            swgohAssetSelectorList.Anchor = System.Windows.Forms.AnchorStyles.Top;
            swgohAssetSelectorList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { assetSelectorColumn1 });
            swgohAssetSelectorList.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            swgohAssetSelectorList.GridLines = true;
            swgohAssetSelectorList.Location = new System.Drawing.Point(0, 36);
            swgohAssetSelectorList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            swgohAssetSelectorList.MultiSelect = false;
            swgohAssetSelectorList.Name = "swgohAssetSelectorList";
            swgohAssetSelectorList.Size = new System.Drawing.Size(804, 528);
            swgohAssetSelectorList.TabIndex = 0;
            swgohAssetSelectorList.TileSize = new System.Drawing.Size(328, 528);
            swgohAssetSelectorList.UseCompatibleStateImageBehavior = false;
            swgohAssetSelectorList.View = System.Windows.Forms.View.Details;
            swgohAssetSelectorList.SelectedIndexChanged += swgohAssetSelectorList_SelectedIndexChanged;
            // 
            // assetSelectorColumn1
            // 
            assetSelectorColumn1.Text = "Select a Bundle";
            assetSelectorColumn1.Width = 528;
            // 
            // searchBar
            // 
            searchBar.Location = new System.Drawing.Point(0, 1);
            searchBar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            searchBar.Name = "searchBar";
            searchBar.PlaceholderText = "Search";
            searchBar.Size = new System.Drawing.Size(804, 27);
            searchBar.TabIndex = 1;
            searchBar.TextChanged += searchBar_TextChanged;
            // 
            // SWGoHAssetSelector
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 562);
            Controls.Add(searchBar);
            Controls.Add(swgohAssetSelectorList);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            Name = "SWGoHAssetSelector";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "AssetStudioGUI-SWGoH - Select Bundle";
            Load += SWGoHAssetSelector_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView swgohAssetSelectorList;
        private System.Windows.Forms.ColumnHeader assetSelectorColumn1;
        private System.Windows.Forms.TextBox searchBar;
    }
}