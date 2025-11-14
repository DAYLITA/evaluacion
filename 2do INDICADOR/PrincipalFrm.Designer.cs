namespace _2do_INDICADOR
{
    partial class PrincipalFrm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrincipalFrm));
            statusStrip1 = new StatusStrip();
            toolStrip1 = new ToolStrip();
            btnAutores = new ToolStripButton();
            btnCategorias = new ToolStripButton();
            btnEditoriales = new ToolStripButton();
            toolStripButton1 = new ToolStripButton();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnAutores, btnCategorias, btnEditoriales, toolStripButton1 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnAutores
            // 
            btnAutores.Image = (Image)resources.GetObject("btnAutores.Image");
            btnAutores.ImageTransparentColor = Color.Magenta;
            btnAutores.Name = "btnAutores";
            btnAutores.Size = new Size(68, 22);
            btnAutores.Text = "Autores";
            btnAutores.Click += this.btnAutores_Click;
            // 
            // btnCategorias
            // 
            btnCategorias.Image = (Image)resources.GetObject("btnCategorias.Image");
            btnCategorias.ImageTransparentColor = Color.Magenta;
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Size = new Size(83, 22);
            btnCategorias.Text = "Categorias";
            btnCategorias.Click += this.btnCategorias_Click;
            // 
            // btnEditoriales
            // 
            btnEditoriales.Image = (Image)resources.GetObject("btnEditoriales.Image");
            btnEditoriales.ImageTransparentColor = Color.Magenta;
            btnEditoriales.Name = "btnEditoriales";
            btnEditoriales.Size = new Size(81, 22);
            btnEditoriales.Text = "Editoriales";
            btnEditoriales.Click += this.btnEditoriales_Click;
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(23, 22);
            toolStripButton1.Text = "toolStripButton1";
            toolStripButton1.Click += this.toolStripButton1_Click;
            // 
            // PrincipalFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(toolStrip1);
            Controls.Add(statusStrip1);
            IsMdiContainer = true;
            Name = "PrincipalFrm";
            Text = "libros-APP";
            WindowState = FormWindowState.Maximized;
            Load += this.PrincipalFrm_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private ToolStrip toolStrip1;
        private ToolStripButton btnAutores;
        private ToolStripButton btnCategorias;
        private ToolStripButton btnEditoriales;
        private ToolStripButton toolStripButton1;
    }
}
