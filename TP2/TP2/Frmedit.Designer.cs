
namespace TP2
{
    partial class Frmedit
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
            this.Txt_saisir = new System.Windows.Forms.GroupBox();
            this.Txt_Dic = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.BtnEff = new System.Windows.Forms.Button();
            this.BtnEn = new System.Windows.Forms.Button();
            this.BtnQui = new System.Windows.Forms.Button();
            this.btnmet = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.Txt_saisir.SuspendLayout();
            this.Txt_Dic.SuspendLayout();
            this.SuspendLayout();
            // 
            // Txt_saisir
            // 
            this.Txt_saisir.Controls.Add(this.BtnQui);
            this.Txt_saisir.Controls.Add(this.BtnEn);
            this.Txt_saisir.Controls.Add(this.BtnEff);
            this.Txt_saisir.Controls.Add(this.textBox1);
            this.Txt_saisir.Location = new System.Drawing.Point(33, 31);
            this.Txt_saisir.Name = "Txt_saisir";
            this.Txt_saisir.Size = new System.Drawing.Size(372, 407);
            this.Txt_saisir.TabIndex = 0;
            this.Txt_saisir.TabStop = false;
            this.Txt_saisir.Text = "Texte à saisir";
            // 
            // Txt_Dic
            // 
            this.Txt_Dic.Controls.Add(this.btnmet);
            this.Txt_Dic.Controls.Add(this.textBox2);
            this.Txt_Dic.Location = new System.Drawing.Point(466, 31);
            this.Txt_Dic.Name = "Txt_Dic";
            this.Txt_Dic.Size = new System.Drawing.Size(298, 407);
            this.Txt_Dic.TabIndex = 0;
            this.Txt_Dic.TabStop = false;
            this.Txt_Dic.Text = "Dictionnaire";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(21, 33);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(332, 308);
            this.textBox1.TabIndex = 0;
            this.textBox1.Validated += new System.EventHandler(this.textBox1_Validated);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(22, 33);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(258, 308);
            this.textBox2.TabIndex = 0;
            // 
            // BtnEff
            // 
            this.BtnEff.Location = new System.Drawing.Point(68, 350);
            this.BtnEff.Name = "BtnEff";
            this.BtnEff.Size = new System.Drawing.Size(88, 42);
            this.BtnEff.TabIndex = 1;
            this.BtnEff.Text = "Effacer";
            this.BtnEff.UseVisualStyleBackColor = true;
            this.BtnEff.Click += new System.EventHandler(this.BtnEff_Click);
            // 
            // BtnEn
            // 
            this.BtnEn.Location = new System.Drawing.Point(174, 350);
            this.BtnEn.Name = "BtnEn";
            this.BtnEn.Size = new System.Drawing.Size(84, 42);
            this.BtnEn.TabIndex = 2;
            this.BtnEn.Text = "Enregister";
            this.BtnEn.UseVisualStyleBackColor = true;
            this.BtnEn.Click += new System.EventHandler(this.BtnEn_Click);
            // 
            // BtnQui
            // 
            this.BtnQui.Location = new System.Drawing.Point(275, 350);
            this.BtnQui.Name = "BtnQui";
            this.BtnQui.Size = new System.Drawing.Size(78, 42);
            this.BtnQui.TabIndex = 3;
            this.BtnQui.Text = "Quitter";
            this.BtnQui.UseVisualStyleBackColor = true;
            this.BtnQui.Click += new System.EventHandler(this.BtnQui_Click);
            // 
            // btnmet
            // 
            this.btnmet.Location = new System.Drawing.Point(61, 362);
            this.btnmet.Name = "btnmet";
            this.btnmet.Size = new System.Drawing.Size(181, 30);
            this.btnmet.TabIndex = 1;
            this.btnmet.Text = "Mettre à jour le dictionnaire";
            this.btnmet.UseVisualStyleBackColor = true;
            // 
            // Frmedit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Txt_Dic);
            this.Controls.Add(this.Txt_saisir);
            this.Name = "Frmedit";
            this.Text = "Editeur";
            this.Txt_saisir.ResumeLayout(false);
            this.Txt_saisir.PerformLayout();
            this.Txt_Dic.ResumeLayout(false);
            this.Txt_Dic.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox Txt_saisir;
        private System.Windows.Forms.Button BtnQui;
        private System.Windows.Forms.Button BtnEn;
        private System.Windows.Forms.Button BtnEff;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.GroupBox Txt_Dic;
        private System.Windows.Forms.Button btnmet;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}