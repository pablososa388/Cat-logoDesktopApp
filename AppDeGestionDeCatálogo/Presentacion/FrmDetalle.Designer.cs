namespace Presentacion
{
    partial class FrmDetalle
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
            this.lblTituloMarca = new System.Windows.Forms.Label();
            this.lblTituloModelo = new System.Windows.Forms.Label();
            this.lblTituloCategoria = new System.Windows.Forms.Label();
            this.lblTituloDescripcion = new System.Windows.Forms.Label();
            this.pboxDetalle = new System.Windows.Forms.PictureBox();
            this.lblTituloPrecio = new System.Windows.Forms.Label();
            this.lblTituloCodigo = new System.Windows.Forms.Label();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.txtCategoria = new System.Windows.Forms.TextBox();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.btnEliminarDetalle = new System.Windows.Forms.Button();
            this.btnModificarDetalle = new System.Windows.Forms.Button();
            this.lblTituloImagen = new System.Windows.Forms.Label();
            this.txtTituloDetalle = new System.Windows.Forms.TextBox();
            this.btnImagenModificar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pboxDetalle)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTituloMarca
            // 
            this.lblTituloMarca.AutoSize = true;
            this.lblTituloMarca.Location = new System.Drawing.Point(314, 39);
            this.lblTituloMarca.Name = "lblTituloMarca";
            this.lblTituloMarca.Size = new System.Drawing.Size(40, 13);
            this.lblTituloMarca.TabIndex = 0;
            this.lblTituloMarca.Text = "Marca:";
            // 
            // lblTituloModelo
            // 
            this.lblTituloModelo.AutoSize = true;
            this.lblTituloModelo.Location = new System.Drawing.Point(314, 91);
            this.lblTituloModelo.Name = "lblTituloModelo";
            this.lblTituloModelo.Size = new System.Drawing.Size(45, 13);
            this.lblTituloModelo.TabIndex = 1;
            this.lblTituloModelo.Text = "Modelo:";
            // 
            // lblTituloCategoria
            // 
            this.lblTituloCategoria.AutoSize = true;
            this.lblTituloCategoria.Location = new System.Drawing.Point(314, 143);
            this.lblTituloCategoria.Name = "lblTituloCategoria";
            this.lblTituloCategoria.Size = new System.Drawing.Size(54, 13);
            this.lblTituloCategoria.TabIndex = 2;
            this.lblTituloCategoria.Text = "Categoría";
            // 
            // lblTituloDescripcion
            // 
            this.lblTituloDescripcion.AutoSize = true;
            this.lblTituloDescripcion.Location = new System.Drawing.Point(621, 32);
            this.lblTituloDescripcion.Name = "lblTituloDescripcion";
            this.lblTituloDescripcion.Size = new System.Drawing.Size(63, 13);
            this.lblTituloDescripcion.TabIndex = 3;
            this.lblTituloDescripcion.Text = "Descripción";
            // 
            // pboxDetalle
            // 
            this.pboxDetalle.Location = new System.Drawing.Point(31, 32);
            this.pboxDetalle.Name = "pboxDetalle";
            this.pboxDetalle.Size = new System.Drawing.Size(230, 294);
            this.pboxDetalle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pboxDetalle.TabIndex = 4;
            this.pboxDetalle.TabStop = false;
            // 
            // lblTituloPrecio
            // 
            this.lblTituloPrecio.AutoSize = true;
            this.lblTituloPrecio.Location = new System.Drawing.Point(314, 195);
            this.lblTituloPrecio.Name = "lblTituloPrecio";
            this.lblTituloPrecio.Size = new System.Drawing.Size(37, 13);
            this.lblTituloPrecio.TabIndex = 5;
            this.lblTituloPrecio.Text = "Precio";
            // 
            // lblTituloCodigo
            // 
            this.lblTituloCodigo.AutoSize = true;
            this.lblTituloCodigo.Location = new System.Drawing.Point(314, 247);
            this.lblTituloCodigo.Name = "lblTituloCodigo";
            this.lblTituloCodigo.Size = new System.Drawing.Size(40, 13);
            this.lblTituloCodigo.TabIndex = 6;
            this.lblTituloCodigo.Text = "Código";
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(379, 32);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.ReadOnly = true;
            this.txtMarca.Size = new System.Drawing.Size(161, 20);
            this.txtMarca.TabIndex = 7;
            // 
            // txtModelo
            // 
            this.txtModelo.Location = new System.Drawing.Point(379, 86);
            this.txtModelo.Name = "txtModelo";
            this.txtModelo.ReadOnly = true;
            this.txtModelo.Size = new System.Drawing.Size(161, 20);
            this.txtModelo.TabIndex = 8;
            // 
            // txtCategoria
            // 
            this.txtCategoria.Location = new System.Drawing.Point(379, 140);
            this.txtCategoria.Name = "txtCategoria";
            this.txtCategoria.ReadOnly = true;
            this.txtCategoria.Size = new System.Drawing.Size(161, 20);
            this.txtCategoria.TabIndex = 9;
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Location = new System.Drawing.Point(577, 64);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.ReadOnly = true;
            this.txtDescripcion.Size = new System.Drawing.Size(161, 20);
            this.txtDescripcion.TabIndex = 10;
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(379, 194);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.ReadOnly = true;
            this.txtPrecio.Size = new System.Drawing.Size(161, 20);
            this.txtPrecio.TabIndex = 11;
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(379, 248);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.ReadOnly = true;
            this.txtCodigo.Size = new System.Drawing.Size(161, 20);
            this.txtCodigo.TabIndex = 12;
            // 
            // btnEliminarDetalle
            // 
            this.btnEliminarDetalle.Location = new System.Drawing.Point(31, 332);
            this.btnEliminarDetalle.Name = "btnEliminarDetalle";
            this.btnEliminarDetalle.Size = new System.Drawing.Size(75, 23);
            this.btnEliminarDetalle.TabIndex = 13;
            this.btnEliminarDetalle.Text = "Eliminar";
            this.btnEliminarDetalle.UseVisualStyleBackColor = true;
            // 
            // btnModificarDetalle
            // 
            this.btnModificarDetalle.Location = new System.Drawing.Point(122, 332);
            this.btnModificarDetalle.Name = "btnModificarDetalle";
            this.btnModificarDetalle.Size = new System.Drawing.Size(75, 23);
            this.btnModificarDetalle.TabIndex = 14;
            this.btnModificarDetalle.Text = "Modificar";
            this.btnModificarDetalle.UseVisualStyleBackColor = true;
            // 
            // lblTituloImagen
            // 
            this.lblTituloImagen.AutoSize = true;
            this.lblTituloImagen.Location = new System.Drawing.Point(314, 294);
            this.lblTituloImagen.Name = "lblTituloImagen";
            this.lblTituloImagen.Size = new System.Drawing.Size(42, 13);
            this.lblTituloImagen.TabIndex = 15;
            this.lblTituloImagen.Text = "Imagen";
            // 
            // txtTituloDetalle
            // 
            this.txtTituloDetalle.BackColor = System.Drawing.SystemColors.Control;
            this.txtTituloDetalle.Location = new System.Drawing.Point(379, 291);
            this.txtTituloDetalle.Name = "txtTituloDetalle";
            this.txtTituloDetalle.Size = new System.Drawing.Size(161, 20);
            this.txtTituloDetalle.TabIndex = 16;
            // 
            // btnImagenModificar
            // 
            this.btnImagenModificar.Location = new System.Drawing.Point(546, 291);
            this.btnImagenModificar.Name = "btnImagenModificar";
            this.btnImagenModificar.Size = new System.Drawing.Size(32, 20);
            this.btnImagenModificar.TabIndex = 17;
            this.btnImagenModificar.Text = "+";
            this.btnImagenModificar.UseVisualStyleBackColor = true;
            this.btnImagenModificar.Click += new System.EventHandler(this.btnImagenModificar_Click);
            // 
            // FrmDetalle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnImagenModificar);
            this.Controls.Add(this.txtTituloDetalle);
            this.Controls.Add(this.lblTituloImagen);
            this.Controls.Add(this.btnModificarDetalle);
            this.Controls.Add(this.btnEliminarDetalle);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.txtCategoria);
            this.Controls.Add(this.txtModelo);
            this.Controls.Add(this.txtMarca);
            this.Controls.Add(this.lblTituloCodigo);
            this.Controls.Add(this.lblTituloPrecio);
            this.Controls.Add(this.pboxDetalle);
            this.Controls.Add(this.lblTituloDescripcion);
            this.Controls.Add(this.lblTituloCategoria);
            this.Controls.Add(this.lblTituloModelo);
            this.Controls.Add(this.lblTituloMarca);
            this.Name = "FrmDetalle";
            this.Text = "Detalle del artículo";
            this.Load += new System.EventHandler(this.FrmDetalle_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pboxDetalle)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTituloMarca;
        private System.Windows.Forms.Label lblTituloModelo;
        private System.Windows.Forms.Label lblTituloCategoria;
        private System.Windows.Forms.Label lblTituloDescripcion;
        private System.Windows.Forms.PictureBox pboxDetalle;
        private System.Windows.Forms.Label lblTituloPrecio;
        private System.Windows.Forms.Label lblTituloCodigo;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.TextBox txtCategoria;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Button btnEliminarDetalle;
        private System.Windows.Forms.Button btnModificarDetalle;
        private System.Windows.Forms.Label lblTituloImagen;
        private System.Windows.Forms.TextBox txtTituloDetalle;
        private System.Windows.Forms.Button btnImagenModificar;
    }
}