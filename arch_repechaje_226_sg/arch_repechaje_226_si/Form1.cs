using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace arch_repechaje_226_si
{
    public partial class Form1 : Form
    {
        Vector v1;
        ArchSec A1, A2, A3, A4, A5;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            v1 = new Vector();
            A1 = new ArchSec();
            A2 = new ArchSec();
            A3 = new ArchSec();
            A4 = new ArchSec();
            A5 = new ArchSec();
        }


        //Archivo 1
        private void grabarVectorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.ShowDialog();
            v1.GrabarVector(saveFileDialog1.FileName);
        }

        private void crearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int i, n, dato;
            saveFileDialog1.ShowDialog();
            A1.Abrir_Grabar(saveFileDialog1.FileName);
            n = int.Parse(Interaction.InputBox("N° de Elementos"));
            for (i = 1; i <= n; i++)
            {
                dato = int.Parse(Interaction.InputBox("Dato " + i + ":"));
                A1.Grabar(dato);
            }
            A1.Cerrar_Grabar();
        }

        private void descargarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            textBox1.Text = A1.Descargar(openFileDialog1.FileName);
        }

        private void cargarVectorOrdenadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            v1.cargarRandomOrdenado(int.Parse(textBox5.Text), int.Parse(textBox6.Text), int.Parse(textBox7.Text));
            textBox1.Text = v1.Descargar();
        }
        //Archivo 2
        private void descargarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            textBox2.Text = A1.Descargar(openFileDialog1.FileName);
        }
        //Archivo 3
        private void descargarToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            textBox3.Text = A1.Descargar(openFileDialog1.FileName);
        }
        //Archivo 4
        private void descargarToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            textBox4.Text = A1.Descargar(openFileDialog1.FileName);
        }
        //Archivo 5
        private void descargarArchivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }
        //Vector
        private void cargarRNdOrdenadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            v1.cargarRandomOrdenado(int.Parse(textBox5.Text), int.Parse(textBox6.Text), int.Parse(textBox7.Text));
            textBox1.Text = v1.Descargar();
        }

        private void cargarToolStripMenuItem_Click(object sender, EventArgs e)
        {

            v1.Cargar(int.Parse(textBox5.Text), int.Parse(textBox6.Text), int.Parse(textBox7.Text));
            textBox1.Text = v1.Descargar();
        }



        private void cargarManualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            v1 = new Vector();
            int ele, tam;
            tam = int.Parse(textBox5.Text);
            for (int i = 1; i <= tam; i++)
            {
                ele = int.Parse(Interaction.InputBox("Ingrese el Elemento " + i + ":", "Cargar Vector"));
                v1.CargarManual(ele);
            }
        }

        private void descargarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox4.Text = v1.Descargar();
        }

        // examen

            //ejercicio 1

        private void ejercicio1ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();

            int ele = 0;
            int frec = 0;

            A1.MayorFrecuencia(openFileDialog1.FileName,
                               ref ele, ref frec);

            textBox2.Text = "Ele = " + ele;
            textBox3.Text = "Frec = " + frec;
        }

        //ejercicio 2

        private void ejercicio2ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            string n1 = openFileDialog1.FileName;

            A1.IntercambiarPares(n1);
        }
    }
}
