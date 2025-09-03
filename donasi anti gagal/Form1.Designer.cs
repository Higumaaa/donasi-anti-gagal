namespace form_donasi_online
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.labelNama = new System.Windows.Forms.Label();
            this.labelNominal = new System.Windows.Forms.Label();
            this.labelMetode = new System.Windows.Forms.Label();
            this.labelWord = new System.Windows.Forms.Label();
            this.textBoxNama = new System.Windows.Forms.TextBox();
            this.textBoxNominal = new System.Windows.Forms.TextBox();
            this.comboBoxMetode = new System.Windows.Forms.ComboBox();
            this.textBoxWord = new System.Windows.Forms.TextBox();
            this.buttonDonate = new System.Windows.Forms.Button();
            this.groupBoxOutput = new System.Windows.Forms.GroupBox();
            this.richTextBoxOutput = new System.Windows.Forms.RichTextBox();
            this.groupBoxOutput.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelNama
            // 
            this.labelNama.AutoSize = true;
            this.labelNama.Location = new System.Drawing.Point(50, 40);
            this.labelNama.Name = "labelNama";
            this.labelNama.Size = new System.Drawing.Size(62, 15);
            this.labelNama.TabIndex = 0;
            this.labelNama.Text = "Nama luw";
            // 
            // labelNominal
            // 
            this.labelNominal.AutoSize = true;
            this.labelNominal.Location = new System.Drawing.Point(50, 80);
            this.labelNominal.Name = "labelNominal";
            this.labelNominal.Size = new System.Drawing.Size(118, 15);
            this.labelNominal.TabIndex = 1;
            this.labelNominal.Text = "nominal berapaeh aje";
            // 
            // labelMetode
            // 
            this.labelMetode.AutoSize = true;
            this.labelMetode.Location = new System.Drawing.Point(50, 120);
            this.labelMetode.Name = "labelMetode";
            this.labelMetode.Size = new System.Drawing.Size(63, 15);
            this.labelMetode.TabIndex = 2;
            this.labelMetode.Text = "bayar pk ap";
            // 
            // labelWord
            // 
            this.labelWord.AutoSize = true;
            this.labelWord.Location = new System.Drawing.Point(50, 160);
            this.labelWord.Name = "labelWord";
            this.labelWord.Size = new System.Drawing.Size(63, 15);
            this.labelWord.TabIndex = 3;
            this.labelWord.Text = "word word";
            // 
            // textBoxNama
            // 
            this.textBoxNama.Location = new System.Drawing.Point(200, 37);
            this.textBoxNama.Name = "textBoxNama";
            this.textBoxNama.Size = new System.Drawing.Size(200, 23);
            this.textBoxNama.TabIndex = 4;
            // 
            // textBoxNominal
            // 
            this.textBoxNominal.Location = new System.Drawing.Point(200, 77);
            this.textBoxNominal.Name = "textBoxNominal";
            this.textBoxNominal.Size = new System.Drawing.Size(200, 23);
            this.textBoxNominal.TabIndex = 5;
            // 
            // comboBoxMetode
            // 
            this.comboBoxMetode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMetode.FormattingEnabled = true;
            this.comboBoxMetode.Location = new System.Drawing.Point(200, 117);
            this.comboBoxMetode.Name = "comboBoxMetode";
            this.comboBoxMetode.Size = new System.Drawing.Size(200, 23);
            this.comboBoxMetode.TabIndex = 6;
            // 
            // textBoxWord
            // 
            this.textBoxWord.Location = new System.Drawing.Point(200, 157);
            this.textBoxWord.Name = "textBoxWord";
            this.textBoxWord.Size = new System.Drawing.Size(200, 23);
            this.textBoxWord.TabIndex = 7;
            // 
            // buttonDonate
            // 
            this.buttonDonate.Location = new System.Drawing.Point(200, 200);
            this.buttonDonate.Name = "buttonDonate";
            this.buttonDonate.Size = new System.Drawing.Size(120, 30);
            this.buttonDonate.TabIndex = 8;
            this.buttonDonate.Text = "donate kan bayar";
            this.buttonDonate.UseVisualStyleBackColor = true;
            this.buttonDonate.Click += new System.EventHandler(this.buttonDonate_Click);
            // 
            // groupBoxOutput
            // 
            this.groupBoxOutput.Controls.Add(this.richTextBoxOutput);
            this.groupBoxOutput.Location = new System.Drawing.Point(50, 250);
            this.groupBoxOutput.Name = "groupBoxOutput";
            this.groupBoxOutput.Size = new System.Drawing.Size(350, 150);
            this.groupBoxOutput.TabIndex = 9;
            this.groupBoxOutput.TabStop = false;
            this.groupBoxOutput.Text = "Output Keluar";
            // 
            // richTextBoxOutput
            // 
            this.richTextBoxOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBoxOutput.Location = new System.Drawing.Point(3, 19);
            this.richTextBoxOutput.Name = "richTextBoxOutput";
            this.richTextBoxOutput.Size = new System.Drawing.Size(344, 128);
            this.richTextBoxOutput.TabIndex = 0;
            this.richTextBoxOutput.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGreen;
            this.ClientSize = new System.Drawing.Size(484, 431);
            this.Controls.Add(this.groupBoxOutput);
            this.Controls.Add(this.buttonDonate);
            this.Controls.Add(this.textBoxWord);
            this.Controls.Add(this.comboBoxMetode);
            this.Controls.Add(this.textBoxNominal);
            this.Controls.Add(this.textBoxNama);
            this.Controls.Add(this.labelWord);
            this.Controls.Add(this.labelMetode);
            this.Controls.Add(this.labelNominal);
            this.Controls.Add(this.labelNama);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBoxOutput.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelNama;
        private System.Windows.Forms.Label labelNominal;
        private System.Windows.Forms.Label labelMetode;
        private System.Windows.Forms.Label labelWord;
        private System.Windows.Forms.TextBox textBoxNama;
        private System.Windows.Forms.TextBox textBoxNominal;
        private System.Windows.Forms.ComboBox comboBoxMetode;
        private System.Windows.Forms.TextBox textBoxWord;
        private System.Windows.Forms.Button buttonDonate;
        private System.Windows.Forms.GroupBox groupBoxOutput;
        private System.Windows.Forms.RichTextBox richTextBoxOutput;
    }
}
