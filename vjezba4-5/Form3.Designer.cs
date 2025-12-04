namespace vjezba4_5
{
    partial class Form3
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
            this.labelIme = new System.Windows.Forms.Label();
            this.labelRaz = new System.Windows.Forms.Label();
            this.labelPrezime = new System.Windows.Forms.Label();
            this.labelUspjeh = new System.Windows.Forms.Label();
            this.textBoxIme = new System.Windows.Forms.TextBox();
            this.textBoxPrezime = new System.Windows.Forms.TextBox();
            this.comboBoxRaz = new System.Windows.Forms.ComboBox();
            this.comboBoxUspjeh = new System.Windows.Forms.ComboBox();
            this.ButtonS = new System.Windows.Forms.Button();
            this.ButtonZ = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelIme
            // 
            this.labelIme.AutoSize = true;
            this.labelIme.Location = new System.Drawing.Point(9, 28);
            this.labelIme.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelIme.Name = "labelIme";
            this.labelIme.Size = new System.Drawing.Size(27, 13);
            this.labelIme.TabIndex = 0;
            this.labelIme.Text = "Ime:";
            // 
            // labelRaz
            // 
            this.labelRaz.AutoSize = true;
            this.labelRaz.Location = new System.Drawing.Point(9, 74);
            this.labelRaz.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelRaz.Name = "labelRaz";
            this.labelRaz.Size = new System.Drawing.Size(44, 13);
            this.labelRaz.TabIndex = 1;
            this.labelRaz.Text = "Razred:";
            // 
            // labelPrezime
            // 
            this.labelPrezime.AutoSize = true;
            this.labelPrezime.Location = new System.Drawing.Point(9, 50);
            this.labelPrezime.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPrezime.Name = "labelPrezime";
            this.labelPrezime.Size = new System.Drawing.Size(47, 13);
            this.labelPrezime.TabIndex = 2;
            this.labelPrezime.Text = "Prezime:";
            this.labelPrezime.Click += new System.EventHandler(this.label3_Click);
            // 
            // labelUspjeh
            // 
            this.labelUspjeh.AutoSize = true;
            this.labelUspjeh.Location = new System.Drawing.Point(9, 101);
            this.labelUspjeh.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelUspjeh.Name = "labelUspjeh";
            this.labelUspjeh.Size = new System.Drawing.Size(43, 13);
            this.labelUspjeh.TabIndex = 3;
            this.labelUspjeh.Text = "Uspjeh:";
            // 
            // textBoxIme
            // 
            this.textBoxIme.Location = new System.Drawing.Point(61, 28);
            this.textBoxIme.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBoxIme.Name = "textBoxIme";
            this.textBoxIme.Size = new System.Drawing.Size(76, 20);
            this.textBoxIme.TabIndex = 4;
            // 
            // textBoxPrezime
            // 
            this.textBoxPrezime.Location = new System.Drawing.Point(61, 50);
            this.textBoxPrezime.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBoxPrezime.Name = "textBoxPrezime";
            this.textBoxPrezime.Size = new System.Drawing.Size(76, 20);
            this.textBoxPrezime.TabIndex = 5;
            // 
            // comboBoxRaz
            // 
            this.comboBoxRaz.FormattingEnabled = true;
            this.comboBoxRaz.Items.AddRange(new object[] {
            "1.A",
            "1.B",
            "1.C",
            "1.D",
            "1.E",
            "1.F",
            "2.A",
            "2.B",
            "2.C",
            "2.D",
            "2.E",
            "2.F",
            "3.A",
            "3.B",
            "3.C",
            "3.D",
            "3.E",
            "3.F",
            "4.A",
            "4.B",
            "4.C",
            "4.D",
            "4.E",
            "4.F",
            "",
            ""});
            this.comboBoxRaz.Location = new System.Drawing.Point(61, 74);
            this.comboBoxRaz.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboBoxRaz.Name = "comboBoxRaz";
            this.comboBoxRaz.Size = new System.Drawing.Size(92, 21);
            this.comboBoxRaz.TabIndex = 6;
            // 
            // comboBoxUspjeh
            // 
            this.comboBoxUspjeh.FormattingEnabled = true;
            this.comboBoxUspjeh.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.comboBoxUspjeh.Location = new System.Drawing.Point(61, 101);
            this.comboBoxUspjeh.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboBoxUspjeh.Name = "comboBoxUspjeh";
            this.comboBoxUspjeh.Size = new System.Drawing.Size(92, 21);
            this.comboBoxUspjeh.TabIndex = 7;
            // 
            // ButtonS
            // 
            this.ButtonS.Location = new System.Drawing.Point(28, 177);
            this.ButtonS.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ButtonS.Name = "ButtonS";
            this.ButtonS.Size = new System.Drawing.Size(54, 21);
            this.ButtonS.TabIndex = 8;
            this.ButtonS.Text = "Spremi";
            this.ButtonS.UseVisualStyleBackColor = true;
            this.ButtonS.Click += new System.EventHandler(this.ButtonS_Click);
            // 
            // ButtonZ
            // 
            this.ButtonZ.Location = new System.Drawing.Point(115, 177);
            this.ButtonZ.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ButtonZ.Name = "ButtonZ";
            this.ButtonZ.Size = new System.Drawing.Size(56, 19);
            this.ButtonZ.TabIndex = 9;
            this.ButtonZ.Text = "Zatvori";
            this.ButtonZ.UseVisualStyleBackColor = true;
            this.ButtonZ.Click += new System.EventHandler(this.ButtonZ_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.ButtonZ);
            this.Controls.Add(this.ButtonS);
            this.Controls.Add(this.comboBoxUspjeh);
            this.Controls.Add(this.comboBoxRaz);
            this.Controls.Add(this.textBoxPrezime);
            this.Controls.Add(this.textBoxIme);
            this.Controls.Add(this.labelUspjeh);
            this.Controls.Add(this.labelPrezime);
            this.Controls.Add(this.labelRaz);
            this.Controls.Add(this.labelIme);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form3";
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelIme;
        private System.Windows.Forms.Label labelRaz;
        private System.Windows.Forms.Label labelPrezime;
        private System.Windows.Forms.Label labelUspjeh;
        private System.Windows.Forms.TextBox textBoxIme;
        private System.Windows.Forms.TextBox textBoxPrezime;
        private System.Windows.Forms.ComboBox comboBoxRaz;
        private System.Windows.Forms.ComboBox comboBoxUspjeh;
        private System.Windows.Forms.Button ButtonS;
        private System.Windows.Forms.Button ButtonZ;
    }
}