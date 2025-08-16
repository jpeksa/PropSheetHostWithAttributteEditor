namespace PropSheetHostWithAttributteEditor
{
    partial class FormMain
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
            this.labelLdapPath = new System.Windows.Forms.Label();
            this.textBoxLdapPath = new System.Windows.Forms.TextBox();
            this.buttonShow = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelLdapPath
            // 
            this.labelLdapPath.AutoSize = true;
            this.labelLdapPath.Location = new System.Drawing.Point(8, 20);
            this.labelLdapPath.Name = "labelLdapPath";
            this.labelLdapPath.Size = new System.Drawing.Size(58, 13);
            this.labelLdapPath.TabIndex = 0;
            this.labelLdapPath.Text = "Ldap path:";
            // 
            // textBoxLdapPath
            // 
            this.textBoxLdapPath.Location = new System.Drawing.Point(139, 17);
            this.textBoxLdapPath.Name = "textBoxLdapPath";
            this.textBoxLdapPath.Size = new System.Drawing.Size(440, 20);
            this.textBoxLdapPath.TabIndex = 1;
            this.textBoxLdapPath.Text = "LDAP://dc.jpek.cz/CN=sap3,OU=JPekUsers,DC=jpek,DC=cz";
            this.textBoxLdapPath.TextChanged += new System.EventHandler(this.textBoxLdapPath_TextChanged);
            // 
            // buttonShow
            // 
            this.buttonShow.Location = new System.Drawing.Point(504, 49);
            this.buttonShow.Name = "buttonShow";
            this.buttonShow.Size = new System.Drawing.Size(75, 23);
            this.buttonShow.TabIndex = 4;
            this.buttonShow.Text = "&Show";
            this.buttonShow.UseVisualStyleBackColor = true;
            this.buttonShow.Click += new System.EventHandler(this.buttonShow_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonClose.Location = new System.Drawing.Point(423, 49);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(75, 23);
            this.buttonClose.TabIndex = 3;
            this.buttonClose.Text = "&Close";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // FormMain
            // 
            this.AcceptButton = this.buttonShow;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonClose;
            this.ClientSize = new System.Drawing.Size(591, 86);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonShow);
            this.Controls.Add(this.textBoxLdapPath);
            this.Controls.Add(this.labelLdapPath);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormMain";
            this.Text = "PropSheetHost with Attribute Editor (pure C#). Do not use this app. in a producti" +
    "on environment!!!";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain_FormClosing);
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelLdapPath;
        private System.Windows.Forms.TextBox textBoxLdapPath;
        private System.Windows.Forms.Button buttonShow;
        private System.Windows.Forms.Button buttonClose;
    }
}

