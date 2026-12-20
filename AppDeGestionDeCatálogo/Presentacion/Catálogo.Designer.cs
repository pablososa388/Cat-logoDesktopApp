namespace Presentacion
{
    partial class Catálogo
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvArticulos = new System.Windows.Forms.DataGridView();
            this.BtnDetalle = new System.Windows.Forms.Button();
            this.btnAgregarGral = new System.Windows.Forms.Button();
            this.pboxArticGral = new System.Windows.Forms.PictureBox();
            this.txtFiltroRapido = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArticulos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pboxArticGral)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvArticulos
            // 
            this.dgvArticulos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvArticulos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArticulos.Location = new System.Drawing.Point(24, 31);
            this.dgvArticulos.Name = "dgvArticulos";
            this.dgvArticulos.Size = new System.Drawing.Size(419, 157);
            this.dgvArticulos.TabIndex = 0;
            this.dgvArticulos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvArticulos_CellDoubleClick);
            this.dgvArticulos.SelectionChanged += new System.EventHandler(this.dgvArticulos_SelectionChanged);
            // 
            // BtnDetalle
            // 
            this.BtnDetalle.Location = new System.Drawing.Point(449, 194);
            this.BtnDetalle.Name = "BtnDetalle";
            this.BtnDetalle.Size = new System.Drawing.Size(75, 23);
            this.BtnDetalle.TabIndex = 2;
            this.BtnDetalle.Text = "Ver detalle";
            this.BtnDetalle.UseVisualStyleBackColor = true;
            this.BtnDetalle.Click += new System.EventHandler(this.BtnDetalle_Click);
            // 
            // btnAgregarGral
            // 
            this.btnAgregarGral.Location = new System.Drawing.Point(169, 194);
            this.btnAgregarGral.Name = "btnAgregarGral";
            this.btnAgregarGral.Size = new System.Drawing.Size(75, 23);
            this.btnAgregarGral.TabIndex = 3;
            this.btnAgregarGral.Text = "Agregar";
            this.btnAgregarGral.UseVisualStyleBackColor = true;
            this.btnAgregarGral.Click += new System.EventHandler(this.btnAgregarGral_Click);
            // 
            // pboxArticGral
            // 
            this.pboxArticGral.Location = new System.Drawing.Point(449, 31);
            this.pboxArticGral.Name = "pboxArticGral";
            this.pboxArticGral.Size = new System.Drawing.Size(157, 157);
            this.pboxArticGral.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pboxArticGral.TabIndex = 4;
            this.pboxArticGral.TabStop = false;
            // 
            // txtFiltroRapido
            // 
            this.txtFiltroRapido.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.txtFiltroRapido.Location = new System.Drawing.Point(12, 197);
            this.txtFiltroRapido.Name = "txtFiltroRapido";
            this.txtFiltroRapido.Size = new System.Drawing.Size(100, 20);
            this.txtFiltroRapido.TabIndex = 5;
            this.txtFiltroRapido.Text = "Buscar";
            this.txtFiltroRapido.TextChanged += new System.EventHandler(this.txtFiltroRapido_TextChanged);
            this.txtFiltroRapido.Enter += new System.EventHandler(this.txtFiltroRapido_Enter);
            this.txtFiltroRapido.Leave += new System.EventHandler(this.txtFiltroRapido_Leave);
            // 
            // Catálogo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtFiltroRapido);
            this.Controls.Add(this.pboxArticGral);
            this.Controls.Add(this.btnAgregarGral);
            this.Controls.Add(this.BtnDetalle);
            this.Controls.Add(this.dgvArticulos);
            this.Name = "Catálogo";
            this.Text = "Catálogo";
            this.Load += new System.EventHandler(this.Catálogo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvArticulos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pboxArticGral)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvArticulos;
        private System.Windows.Forms.Button BtnDetalle;
        private System.Windows.Forms.Button btnAgregarGral;
        private System.Windows.Forms.PictureBox pboxArticGral;
        private System.Windows.Forms.TextBox txtFiltroRapido;
    }
}

