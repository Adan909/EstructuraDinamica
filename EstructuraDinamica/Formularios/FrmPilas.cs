using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Windows.Forms;

namespace EstructuraDinamica.Formularios
{
    public partial class FrmPilas : Form
    {
        Stack<int> pila = new Stack<int>(); //creacion de la pila
        public FrmPilas()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            int elemento = int.Parse(tbNumero.Text);
            pila.Push(elemento); //Agregar un elemento a la pila

            lblFila.Text = MostrarElementos();
            tbNumero.Clear();
            tbNumero.Focus();
        }

        private string MostrarElementos()
        {
            string msn = "";

            foreach (int i in pila)
            {
                msn += " " + i.ToString() + " |";
            }
            return msn;

        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            try
            {
                pila.Pop();
                lblFila.Text = MostrarElementos();

            } catch (InvalidOperationException)
            {
                MessageBox.Show("Estimado Usuario, no se puede eliminar el elemento porque la fila esta vacia.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnPeek_Click(object sender, EventArgs e)
        
        {
            try
            {
                MessageBox.Show($"{pila.Peek()}", "Ultimo elemento ingresado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show("Ingrese un numero valido");
            }
        }
    }
}
