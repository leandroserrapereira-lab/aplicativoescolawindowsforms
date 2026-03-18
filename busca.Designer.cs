namespace APLICATIVO__ESCOLA
{
    partial class busca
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
            this.components = new System.ComponentModel.Container();
            this.dataSet1 = new APLICATIVO__ESCOLA.DataSet1();
            this.dataSet1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.menuStrip3 = new System.Windows.Forms.MenuStrip();
            this.aLUNOToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nOMEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nOTAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1BindingSource)).BeginInit();
            this.menuStrip3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "DataSet1";
            this.dataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dataSet1BindingSource
            // 
            this.dataSet1BindingSource.DataSource = this.dataSet1;
            this.dataSet1BindingSource.Position = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(142, 221);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(0, 210);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 3;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // menuStrip3
            // 
            this.menuStrip3.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aLUNOToolStripMenuItem,
            this.nOMEToolStripMenuItem,
            this.nOTAToolStripMenuItem});
            this.menuStrip3.Location = new System.Drawing.Point(0, 0);
            this.menuStrip3.Name = "menuStrip3";
            this.menuStrip3.Size = new System.Drawing.Size(800, 24);
            this.menuStrip3.TabIndex = 4;
            this.menuStrip3.Text = "menuStrip3";
            // 
            // aLUNOToolStripMenuItem
            // 
            this.aLUNOToolStripMenuItem.Image = global::APLICATIVO__ESCOLA.Properties.Resources.download__7_;
            this.aLUNOToolStripMenuItem.Name = "aLUNOToolStripMenuItem";
            this.aLUNOToolStripMenuItem.Size = new System.Drawing.Size(78, 20);
            this.aLUNOToolStripMenuItem.Text = "ALUNO ";
            // 
            // nOMEToolStripMenuItem
            // 
            this.nOMEToolStripMenuItem.Image = global::APLICATIVO__ESCOLA.Properties.Resources.download__7_;
            this.nOMEToolStripMenuItem.Name = "nOMEToolStripMenuItem";
            this.nOMEToolStripMenuItem.Size = new System.Drawing.Size(73, 20);
            this.nOMEToolStripMenuItem.Text = "NOME ";
            // 
            // nOTAToolStripMenuItem
            // 
            this.nOTAToolStripMenuItem.Image = global::APLICATIVO__ESCOLA.Properties.Resources.download__7_;
            this.nOTAToolStripMenuItem.Name = "nOTAToolStripMenuItem";
            this.nOTAToolStripMenuItem.Size = new System.Drawing.Size(69, 20);
            this.nOTAToolStripMenuItem.Text = "NOTA ";
            // 
            // busca
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::APLICATIVO__ESCOLA.Properties.Resources.download__4_;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.menuStrip3);
            this.Name = "busca";
            this.Text = "busca";
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1BindingSource)).EndInit();
            this.menuStrip3.ResumeLayout(false);
            this.menuStrip3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.BindingSource dataSet1BindingSource;
        private DataSet1 dataSet1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.MenuStrip menuStrip3;
        private System.Windows.Forms.ToolStripMenuItem aLUNOToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nOMEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nOTAToolStripMenuItem;
    }
}