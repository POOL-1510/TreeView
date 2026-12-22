using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PracticaTreeView
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            TreeNode raiz = tvAsignaturas.Nodes.Add("Asignaturas");
            TreeNode programacion = raiz.Nodes.Add("Programación");
            programacion.Nodes.Add("C#");
            programacion.Nodes.Add("Windows Forms");
            TreeNode redes = raiz.Nodes.Add("Redes");
            redes.Nodes.Add("Enrutamiento");
            redes.Nodes.Add("LAN");
            tvAsignaturas.ExpandAll();

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            TreeNode padre = tvAsignaturas.SelectedNode;
            string nombre = txtAsignatura.Text.Trim();

            if (padre == null || nombre == "")
            {
                MessageBox.Show(this, "Selecciona un nodo y escribe un nombre.");
                return;
            }

            padre.Nodes.Add(nombre);
            padre.Expand();
            txtAsignatura.Clear();

        }

        private void btnExpandir_Click(object sender, EventArgs e)
        {
            tvAsignaturas.ExpandAll();
        }

        private void btnContraer_Click(object sender, EventArgs e)
        {
            tvAsignaturas.CollapseAll();
        }

        private void tvAsignaturas_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node != null)
                lblSeleccion.Text = "Elemento seleccionado: " + e.Node.Text;
        }

        private void btnRaiz_Click(object sender, EventArgs e)
        {
            string nombreNodo = txtAsignatura.Text.Trim();

            if (string.IsNullOrEmpty(nombreNodo))
            {
                MessageBox.Show("Escribe un nombre para la raíz.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAsignatura.Focus();
                return;
            }

            // Agrega el elemento directamente como nodo raíz del TreeView
            tvAsignaturas.Nodes.Add(nombreNodo);

            // Limpia el cuadro de texto y devuelve el foco para seguir escribiendo
            txtAsignatura.Clear();
            txtAsignatura.Focus();
        }
    }
}
