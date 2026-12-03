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

namespace archivos_codegunner226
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



        //--------------------------------- vector ----------------------------------------------------
        private void cargarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //int tam, a, b;
            //tam = int.Parse(Interaction.InputBox("Ingrese el Tamaño del Vector"));
            //a = int.Parse(Interaction.InputBox("Ingrese el inicio de rango de números aleatorios"));
            //b = int.Parse(Interaction.InputBox("Ingrese el final de rango de números aleatorios"));
            //v1.Cargar(tam, a, b);

            v1.Cargar(int.Parse(textBox5.Text), int.Parse(textBox6.Text), int.Parse(textBox7.Text));
            textBox1.Text = v1.Descargar();
        }



        private void cargarManualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //v1 = new Vector();
            //int ele, tam;
            //tam = int.Parse(Interaction.InputBox("Ingrese el Tamaño del Vector"));
            //for (int i = 1; i <= tam; i++)
            //{
            //    ele = int.Parse(Interaction.InputBox("Ingrese el Elemento " + i + ":"));
            //    v1.CargarManual(ele);
            //}

            v1 = new Vector();
            int ele, tam;
            tam = int.Parse(textBox5.Text);
            for (int i = 1; i <= tam; i++)
            {
                ele = int.Parse(Interaction.InputBox("Ingrese el Elemento " + i + ":"));
                v1.CargarManual(ele);
            }
        }



        private void descargarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox4.Text = v1.Descargar();
            
        }



        //---------------------------------archivo 1----------------------------------------------------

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



        private void mediaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }



        private void mayorToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }



        private void cargarFibonacciToolStripMenuItem_Click(object sender, EventArgs e)
        {
      
        }



        private void cargarNotasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }



        private void seleccionarAprobadosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }


        private void busquedaBinariaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }


        private void invertirArchivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
     
        }



        private void uniónOrdenadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
     
        }



        private void cargarVectorOrdenadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //int tam, a, b;
            //tam = int.Parse(Interaction.InputBox("Ingrese el Tamaño del Vector"));
            //a = int.Parse(Interaction.InputBox("Ingrese el inicio de rango de números aleatorios"));
            //b = int.Parse(Interaction.InputBox("Ingrese el final de rango de números aleatorios"));
            //v1.cargarRandomOrdenado(tam, a, b);

            v1.cargarRandomOrdenado(int.Parse(textBox5.Text), int.Parse(textBox6.Text), int.Parse(textBox7.Text));
            textBox1.Text = v1.Descargar();
        }



        //---------------------------------archivo 2----------------------------------------------------


        private void descargarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            textBox2.Text = A1.Descargar(openFileDialog1.FileName);
        }

     

        //---------------------------------archivo 3----------------------------------------------------
        private void descargarToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            textBox3.Text = A1.Descargar(openFileDialog1.FileName);
        }

        //---------------------------------archivo 4----------------------------------------------------
        private void descargarToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            textBox4.Text = A1.Descargar(openFileDialog1.FileName);
        }


        //---------------------------------practico----------------------------------------------------

        private void ejercicio1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void ejercicio2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void ejercicio3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void ejercicio4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void ejercicio5ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void ejercicio6ToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void ejercicio7ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }



        private void ejercicio8ToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void ejercicio9ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ejercicio10ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void descargarArchivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            textBox8.Text = A1.Descargar(openFileDialog1.FileName);
        }

        private void cargarRNdVectorOrdenadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            v1.cargarRandomOrdenado(int.Parse(textBox5.Text), int.Parse(textBox6.Text), int.Parse(textBox7.Text));
            textBox1.Text = v1.Descargar();
        }

    

        // examen

        private void ejercicio1ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            string narch1 = openFileDialog1.FileName;

            saveFileDialog1.ShowDialog();
            string narch2 = saveFileDialog1.FileName;

            saveFileDialog1.ShowDialog();
            string narch3 = saveFileDialog1.FileName;

            A1.ParesFrecuencia(narch1, ref A2, narch2,
                              ref A3, narch3);
        }


        private void ejercicio2ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir3 = new OpenFileDialog();
            OpenFileDialog abrir4 = new OpenFileDialog();

            openFileDialog1.ShowDialog();
            string n1 = openFileDialog1.FileName;

            openFileDialog2.ShowDialog();
            string n2 = openFileDialog2.FileName;

            abrir3.ShowDialog();
            string n3 = abrir3.FileName;

            abrir4.ShowDialog();
            string n4 = abrir4.FileName;

            saveFileDialog1.ShowDialog();
            string n5 = saveFileDialog1.FileName;

            A1.UnionCuatro(n1, ref A2, n2,
                           ref A3, n3, ref A4, n4,
                           ref A5, n5);
        }

    }
}
