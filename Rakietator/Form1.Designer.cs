
namespace Rakietator
{
    partial class Form1
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.PLOT_PRESURE = new ScottPlot.WinForms.FormsPlot();
            this.PLOT_TEMP = new ScottPlot.WinForms.FormsPlot();
            this.PLOT_3 = new ScottPlot.WinForms.FormsPlot();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1494, 917);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(791, 421);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "MAIN";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.PLOT_3);
            this.tabPage2.Controls.Add(this.PLOT_TEMP);
            this.tabPage2.Controls.Add(this.PLOT_PRESURE);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1486, 888);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "DATA";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.comboBox2);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Location = new System.Drawing.Point(8, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 170);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "INTERFACE";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(55, 130);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(85, 34);
            this.button1.TabIndex = 2;
            this.button1.Text = "CONNECT";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(12, 86);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(182, 24);
            this.comboBox2.TabIndex = 1;
            this.comboBox2.Text = "500 kbps";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(12, 37);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(182, 24);
            this.comboBox1.TabIndex = 0;
            this.comboBox1.Text = "COM10";
            // 
            // PLOT_PRESURE
            // 
            this.PLOT_PRESURE.DisplayScale = 0F;
            this.PLOT_PRESURE.Location = new System.Drawing.Point(8, 8);
            this.PLOT_PRESURE.Name = "PLOT_PRESURE";
            this.PLOT_PRESURE.Size = new System.Drawing.Size(447, 190);
            this.PLOT_PRESURE.TabIndex = 0;
            // 
            // PLOT_TEMP
            // 
            this.PLOT_TEMP.DisplayScale = 0F;
            this.PLOT_TEMP.Location = new System.Drawing.Point(8, 217);
            this.PLOT_TEMP.Name = "PLOT_TEMP";
            this.PLOT_TEMP.Size = new System.Drawing.Size(447, 190);
            this.PLOT_TEMP.TabIndex = 1;
            // 
            // PLOT_3
            // 
            this.PLOT_3.DisplayScale = 0F;
            this.PLOT_3.Location = new System.Drawing.Point(8, 423);
            this.PLOT_3.Name = "PLOT_3";
            this.PLOT_3.Size = new System.Drawing.Size(447, 190);
            this.PLOT_3.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1480, 775);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Rakietator v1.0";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TabPage tabPage2;
        private ScottPlot.WinForms.FormsPlot PLOT_PRESURE;
        private ScottPlot.WinForms.FormsPlot PLOT_3;
        private ScottPlot.WinForms.FormsPlot PLOT_TEMP;
    }
}

