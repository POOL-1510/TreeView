namespace PracticaTreeView
{
    partial class Form1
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
            this.tvAsignaturas = new System.Windows.Forms.TreeView();
            this.txtAsignatura = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnExpandir = new System.Windows.Forms.Button();
            this.lblSeleccion = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.btnContraer = new System.Windows.Forms.Button();
            this.btnRaiz = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tvAsignaturas
            // 
            this.tvAsignaturas.Location = new System.Drawing.Point(45, 27);
            this.tvAsignaturas.Name = "tvAsignaturas";
            this.tvAsignaturas.Size = new System.Drawing.Size(689, 300);
            this.tvAsignaturas.TabIndex = 0;
            this.tvAsignaturas.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvAsignaturas_AfterSelect);
            // 
            // txtAsignatura
            // 
            this.txtAsignatura.Location = new System.Drawing.Point(333, 347);
            this.txtAsignatura.Name = "txtAsignatura";
            this.txtAsignatura.Size = new System.Drawing.Size(170, 20);
            this.txtAsignatura.TabIndex = 1;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(316, 377);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 2;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnExpandir
            // 
            this.btnExpandir.Location = new System.Drawing.Point(397, 377);
            this.btnExpandir.Name = "btnExpandir";
            this.btnExpandir.Size = new System.Drawing.Size(75, 23);
            this.btnExpandir.TabIndex = 3;
            this.btnExpandir.Text = "Expandir";
            this.btnExpandir.UseVisualStyleBackColor = true;
            this.btnExpandir.Click += new System.EventHandler(this.btnExpandir_Click);
            // 
            // lblSeleccion
            // 
            this.lblSeleccion.AutoSize = true;
            this.lblSeleccion.Location = new System.Drawing.Point(74, 382);
            this.lblSeleccion.Name = "lblSeleccion";
            this.lblSeleccion.Size = new System.Drawing.Size(169, 13);
            this.lblSeleccion.TabIndex = 4;
            this.lblSeleccion.Text = "Elemento Seleccionado: (ninguno)";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(217, 350);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(110, 13);
            this.lblNombre.TabIndex = 5;
            this.lblNombre.Text = "Nombre del elemento:";
            // 
            // btnContraer
            // 
            this.btnContraer.Location = new System.Drawing.Point(478, 377);
            this.btnContraer.Name = "btnContraer";
            this.btnContraer.Size = new System.Drawing.Size(75, 23);
            this.btnContraer.TabIndex = 6;
            this.btnContraer.Text = "Contraer";
            this.btnContraer.UseVisualStyleBackColor = true;
            this.btnContraer.Click += new System.EventHandler(this.btnContraer_Click);
            // 
            // btnRaiz
            // 
            this.btnRaiz.Location = new System.Drawing.Point(559, 377);
            this.btnRaiz.Name = "btnRaiz";
            this.btnRaiz.Size = new System.Drawing.Size(95, 23);
            this.btnRaiz.TabIndex = 7;
            this.btnRaiz.Text = "Añadir Raiz";
            this.btnRaiz.UseVisualStyleBackColor = true;
            this.btnRaiz.Click += new System.EventHandler(this.btnRaiz_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRaiz);
            this.Controls.Add(this.btnContraer);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblSeleccion);
            this.Controls.Add(this.btnExpandir);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.txtAsignatura);
            this.Controls.Add(this.tvAsignaturas);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TreeView tvAsignaturas;
        private System.Windows.Forms.TextBox txtAsignatura;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnExpandir;
        private System.Windows.Forms.Label lblSeleccion;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Button btnContraer;
        private System.Windows.Forms.Button btnRaiz;
    }
}

