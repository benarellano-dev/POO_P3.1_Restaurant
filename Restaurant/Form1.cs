using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Restaurant.Models;


namespace Restaurant
{
    public partial class Form1 : Form
    {

        public List<Restaurant.Models.Menu> orden = new List<Restaurant.Models.Menu>();
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_enviar_Click(object sender, EventArgs e)
        {
            //Capturar orden
            int numeroMesa = int.Parse(txt_nomesa.Text);

            string tipoBebida = txt_tipobebida.Text;
            int precioBebida = int.Parse(txt_preciobebida.Text);

            string tipoPostre = txt_nombrepostre.Text;
            int precioPostre = int.Parse(txt_preciopostre.Text);

            string nombrePlatillo = txt_nombreplatillo.Text;
            int precioPlatillo = int.Parse(txt_precioplatillo.Text);

            //Crear opciones de agregacion en el menu
            Bebida bebida = new Bebida(tipoBebida, precioBebida);
            Platillo platillo = new Platillo(nombrePlatillo, precioPlatillo);
            Postre postre = new Postre(tipoPostre, precioPostre);
            

            //Crear Menu y agregar a la lista de ordenes
            Restaurant.Models.Menu menu = new Restaurant.Models.Menu(numeroMesa, bebida, platillo, postre);
            orden.Add(menu);

            MessageBox.Show("Haz enviado una orden a la cocina");


        }

        private void btn_mostrar_Click(object sender, EventArgs e)
        {
            if (orden.Count == 0)
            {
                MessageBox.Show("No hay ordenes en curso");
            }
            foreach (var menu in orden)
            { MessageBox.Show(menu.ToString(), "Orden en proceso.."); }
        }
    }
}
