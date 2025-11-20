namespace CatalogSwitcher
{
    partial class CatalogSwitcherForm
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
            this.filesList = new System.Windows.Forms.ListBox();
            this.renameServer = new System.Windows.Forms.TextBox();
            this.applyBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listBoxInstruction = new System.Windows.Forms.Label();
            this.changesList = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.renameDatabase = new System.Windows.Forms.TextBox();
            this.aboutLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // filesList
            // 
            this.filesList.AllowDrop = true;
            this.filesList.FormattingEnabled = true;
            this.filesList.HorizontalScrollbar = true;
            this.filesList.ItemHeight = 20;
            this.filesList.Location = new System.Drawing.Point(0, 40);
            this.filesList.Name = "filesList";
            this.filesList.Size = new System.Drawing.Size(712, 284);
            this.filesList.TabIndex = 0;
            // 
            // renameServer
            // 
            this.renameServer.Location = new System.Drawing.Point(718, 321);
            this.renameServer.Name = "renameServer";
            this.renameServer.Size = new System.Drawing.Size(484, 26);
            this.renameServer.TabIndex = 1;
            // 
            // applyBtn
            // 
            this.applyBtn.Location = new System.Drawing.Point(813, 546);
            this.applyBtn.Name = "applyBtn";
            this.applyBtn.Size = new System.Drawing.Size(307, 36);
            this.applyBtn.TabIndex = 2;
            this.applyBtn.Text = "Apply";
            this.applyBtn.UseVisualStyleBackColor = true;
            this.applyBtn.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(865, 298);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(225, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Rename Server and Database";
            // 
            // listBoxInstruction
            // 
            this.listBoxInstruction.AutoSize = true;
            this.listBoxInstruction.Location = new System.Drawing.Point(12, 13);
            this.listBoxInstruction.Name = "listBoxInstruction";
            this.listBoxInstruction.Size = new System.Drawing.Size(169, 20);
            this.listBoxInstruction.TabIndex = 4;
            this.listBoxInstruction.Text = "Insert RPT Files Below";
            // 
            // changesList
            // 
            this.changesList.FormattingEnabled = true;
            this.changesList.HorizontalScrollbar = true;
            this.changesList.ItemHeight = 20;
            this.changesList.Location = new System.Drawing.Point(0, 350);
            this.changesList.Name = "changesList";
            this.changesList.Size = new System.Drawing.Size(712, 344);
            this.changesList.TabIndex = 5;
            this.changesList.SelectedIndexChanged += new System.EventHandler(this.ChangesList_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 327);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Servers and Databases:";
            // 
            // renameDatabase
            // 
            this.renameDatabase.Location = new System.Drawing.Point(719, 350);
            this.renameDatabase.Name = "renameDatabase";
            this.renameDatabase.Size = new System.Drawing.Size(484, 26);
            this.renameDatabase.TabIndex = 7;
            // 
            // aboutLabel
            // 
            this.aboutLabel.AutoSize = true;
            this.aboutLabel.Location = new System.Drawing.Point(1151, 672);
            this.aboutLabel.Name = "aboutLabel";
            this.aboutLabel.Size = new System.Drawing.Size(52, 20);
            this.aboutLabel.TabIndex = 8;
            this.aboutLabel.Text = "About";
            this.aboutLabel.Click += new System.EventHandler(this.aboutLabel_Click);
            // 
            // CatalogSwitcherForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1214, 701);
            this.Controls.Add(this.aboutLabel);
            this.Controls.Add(this.renameDatabase);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.changesList);
            this.Controls.Add(this.listBoxInstruction);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.applyBtn);
            this.Controls.Add(this.renameServer);
            this.Controls.Add(this.filesList);
            this.Name = "CatalogSwitcherForm";
            this.Text = "Crystal Connection Changer";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox filesList;
        private System.Windows.Forms.TextBox renameServer;
        private System.Windows.Forms.Button applyBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label listBoxInstruction;
        private System.Windows.Forms.ListBox changesList;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox renameDatabase;
        private System.Windows.Forms.Label aboutLabel;
    }
}

