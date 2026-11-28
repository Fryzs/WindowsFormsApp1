namespace WindowsFormsApp1
{
    partial class Main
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
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.BrandButton = new System.Windows.Forms.Button();
            this.CountryButton = new System.Windows.Forms.Button();
            this.Upper_materialButton = new System.Windows.Forms.Button();
            this.Sole_materialButton = new System.Windows.Forms.Button();
            this.Target_audienceButton = new System.Windows.Forms.Button();
            this.Shoe_catalogButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BrandButton
            // 
            this.BrandButton.Location = new System.Drawing.Point(20, 156);
            this.BrandButton.Name = "BrandButton";
            this.BrandButton.Size = new System.Drawing.Size(210, 40);
            this.BrandButton.TabIndex = 0;
            this.BrandButton.Text = "Бренд";
            this.BrandButton.UseVisualStyleBackColor = true;
            this.BrandButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // CountryButton
            // 
            this.CountryButton.Location = new System.Drawing.Point(250, 156);
            this.CountryButton.Name = "CountryButton";
            this.CountryButton.Size = new System.Drawing.Size(210, 40);
            this.CountryButton.TabIndex = 1;
            this.CountryButton.Text = "Країна";
            this.CountryButton.UseVisualStyleBackColor = true;
            this.CountryButton.Click += new System.EventHandler(this.button2_Click);
            // 
            // Upper_materialButton
            // 
            this.Upper_materialButton.Location = new System.Drawing.Point(20, 206);
            this.Upper_materialButton.Name = "Upper_materialButton";
            this.Upper_materialButton.Size = new System.Drawing.Size(210, 40);
            this.Upper_materialButton.TabIndex = 2;
            this.Upper_materialButton.Text = "Матеріал верха";
            this.Upper_materialButton.UseVisualStyleBackColor = true;
            this.Upper_materialButton.Click += new System.EventHandler(this.Upper_materialButton_Click);
            // 
            // Sole_materialButton
            // 
            this.Sole_materialButton.Location = new System.Drawing.Point(250, 206);
            this.Sole_materialButton.Name = "Sole_materialButton";
            this.Sole_materialButton.Size = new System.Drawing.Size(210, 40);
            this.Sole_materialButton.TabIndex = 3;
            this.Sole_materialButton.Text = "Матеріал підошви";
            this.Sole_materialButton.UseVisualStyleBackColor = true;
            this.Sole_materialButton.Click += new System.EventHandler(this.Sole_materialButton_Click);
            // 
            // Target_audienceButton
            // 
            this.Target_audienceButton.Location = new System.Drawing.Point(20, 256);
            this.Target_audienceButton.Name = "Target_audienceButton";
            this.Target_audienceButton.Size = new System.Drawing.Size(210, 40);
            this.Target_audienceButton.TabIndex = 4;
            this.Target_audienceButton.Text = "Цільова аудиторія";
            this.Target_audienceButton.UseVisualStyleBackColor = true;
            this.Target_audienceButton.Click += new System.EventHandler(this.Target_audienceButton_Click);
            // 
            // Shoe_catalogButton
            // 
            this.Shoe_catalogButton.Location = new System.Drawing.Point(20, 90);
            this.Shoe_catalogButton.Name = "Shoe_catalogButton";
            this.Shoe_catalogButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.Shoe_catalogButton.Size = new System.Drawing.Size(440, 52);
            this.Shoe_catalogButton.TabIndex = 5;
            this.Shoe_catalogButton.Text = "Каталог взуття";
            this.Shoe_catalogButton.UseVisualStyleBackColor = true;
            this.Shoe_catalogButton.Click += new System.EventHandler(this.Shoe_catalogButton_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Каталог взуття";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new System.Drawing.Point(22, 56);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Оберіть таблицю для перегляду та редагування";
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 316);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.Shoe_catalogButton);
            this.Controls.Add(this.Target_audienceButton);
            this.Controls.Add(this.Sole_materialButton);
            this.Controls.Add(this.Upper_materialButton);
            this.Controls.Add(this.CountryButton);
            this.Controls.Add(this.BrandButton);
            this.Name = "Main";
            this.Text = "Головна";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Button BrandButton;
        private System.Windows.Forms.Button CountryButton;
        private System.Windows.Forms.Button Upper_materialButton;
        private System.Windows.Forms.Button Sole_materialButton;
        private System.Windows.Forms.Button Target_audienceButton;
        private System.Windows.Forms.Button Shoe_catalogButton;
    }
}