namespace AssetStudioGUI
{
    partial class VersionEntryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VersionEntryForm));
            assetVersionEntryBox = new System.Windows.Forms.TextBox();
            submitAssetVersion = new System.Windows.Forms.Button();
            assetVersionEntryLabel = new System.Windows.Forms.Label();
            btnGetVersionFromGithub = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // assetVersionEntryBox
            // 
            assetVersionEntryBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            assetVersionEntryBox.Font = new System.Drawing.Font("Segoe UI", 17F);
            assetVersionEntryBox.Location = new System.Drawing.Point(96, 140);
            assetVersionEntryBox.Name = "assetVersionEntryBox";
            assetVersionEntryBox.Size = new System.Drawing.Size(400, 45);
            assetVersionEntryBox.TabIndex = 0;
            // 
            // submitAssetVersion
            // 
            submitAssetVersion.Location = new System.Drawing.Point(306, 191);
            submitAssetVersion.Name = "submitAssetVersion";
            submitAssetVersion.Size = new System.Drawing.Size(190, 29);
            submitAssetVersion.TabIndex = 1;
            submitAssetVersion.Text = "Submit";
            submitAssetVersion.UseVisualStyleBackColor = true;
            submitAssetVersion.Click += submitAssetVersion_Click;
            // 
            // assetVersionEntryLabel
            // 
            assetVersionEntryLabel.AutoSize = true;
            assetVersionEntryLabel.Font = new System.Drawing.Font("Segoe UI", 17F);
            assetVersionEntryLabel.Location = new System.Drawing.Point(163, 78);
            assetVersionEntryLabel.Name = "assetVersionEntryLabel";
            assetVersionEntryLabel.Size = new System.Drawing.Size(266, 40);
            assetVersionEntryLabel.TabIndex = 2;
            assetVersionEntryLabel.Text = "Enter Asset Version:";
            // 
            // btnGetVersionFromGithub
            // 
            btnGetVersionFromGithub.Location = new System.Drawing.Point(96, 191);
            btnGetVersionFromGithub.Name = "btnGetVersionFromGithub";
            btnGetVersionFromGithub.Size = new System.Drawing.Size(190, 29);
            btnGetVersionFromGithub.TabIndex = 3;
            btnGetVersionFromGithub.Text = "Get Version from GitHub";
            btnGetVersionFromGithub.UseVisualStyleBackColor = true;
            btnGetVersionFromGithub.Click += btnGetVersionFromGithub_Click;
            // 
            // VersionEntryForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(592, 324);
            Controls.Add(btnGetVersionFromGithub);
            Controls.Add(assetVersionEntryLabel);
            Controls.Add(submitAssetVersion);
            Controls.Add(assetVersionEntryBox);
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "VersionEntryForm";
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "AssetStudioGUI-SWGoH - Enter Asset Version";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox assetVersionEntryBox;
        private System.Windows.Forms.Button submitAssetVersion;
        private System.Windows.Forms.Label assetVersionEntryLabel;
        private System.Windows.Forms.Button btnGetVersionFromGithub;
    }
}