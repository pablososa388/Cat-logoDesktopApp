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
            this.btnBuscarGral = new System.Windows.Forms.Button();
            this.pboxArticGral = new System.Windows.Forms.PictureBox();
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
            this.dgvArticulos.SelectionChanged += new System.EventHandler(this.dgvArticulos_SelectionChanged);
            // 
            // BtnDetalle
            // 
            this.BtnDetalle.Location = new System.Drawing.Point(133, 194);
            this.BtnDetalle.Name = "BtnDetalle";
            this.BtnDetalle.Size = new System.Drawing.Size(75, 23);
            this.BtnDetalle.TabIndex = 2;
            this.BtnDetalle.Text = "Ver detalle";
            this.BtnDetalle.UseVisualStyleBackColor = true;
            // 
            // btnBuscarGral
            // 
            this.btnBuscarGral.Location = new System.Drawing.Point(24, 194);
            this.btnBuscarGral.Name = "btnBuscarGral";
            this.btnBuscarGral.Size = new System.Drawing.Size(75, 23);
            this.btnBuscarGral.TabIndex = 3;
            this.btnBuscarGral.Text = "Buscar";
            this.btnBuscarGral.UseVisualStyleBackColor = true;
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
            // Catálogo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pboxArticGral);
            this.Controls.Add(this.btnBuscarGral);
            this.Controls.Add(this.BtnDetalle);
            this.Controls.Add(this.dgvArticulos);
            this.Name = "Catálogo";
            this.Text = "Catálogo";
            this.Load += new System.EventHandler(this.Catálogo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvArticulos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pboxArticGral)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvArticulos;
        private System.Windows.Forms.Button BtnDetalle;
        private System.Windows.Forms.Button btnBuscarGral;
        private System.Windows.Forms.PictureBox pboxArticGral;
    }
}

