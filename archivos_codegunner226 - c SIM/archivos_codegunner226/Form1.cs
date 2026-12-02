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
        ArchSec A1, A2, A3, A4;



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
            openFileDialog1.ShowDialog();
            textBox3.Text = A1.Media(openFileDialog1.FileName).ToString();
        }



        private void mayorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            textBox3.Text = A1.Mayor(openFileDialog1.FileName).ToString();
        }



        private void cargarFibonacciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int n = int.Parse(Interaction.InputBox("Ingrese el número de elementos"));
            saveFileDialog1.ShowDialog();
            A1.CargarFibonacci(saveFileDialog1.FileName, n);
        }



        private void cargarNotasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }



        private void seleccionarAprobadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            saveFileDialog1.ShowDialog();
            A1.SeleccionarAprobados(openFileDialog1.FileName, ref A2, saveFileDialog1.FileName);
        }


        private void busquedaBinariaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int dato1;
            openFileDialog1.ShowDialog();
            dato1 = int.Parse(Interaction.InputBox("Dato:"));
            textBox2.Text = A1.BusquedaBinaria(openFileDialog1.FileName, dato1).ToString();
        }


        private void invertirArchivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            saveFileDialog1.ShowDialog();
            A1.InvertirArh(openFileDialog1.FileName, ref A2, saveFileDialog1.FileName);
        }



        private void uniónOrdenadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog(); 
            openFileDialog2.ShowDialog(); 
            saveFileDialog1.ShowDialog(); 
            A1.Union(openFileDialog1.FileName, ref A2, openFileDialog2.FileName, ref A3, saveFileDialog1.FileName);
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
            openFileDialog1.ShowDialog();
            textBox3.Text = A1.acumularSerieFib(openFileDialog1.FileName).ToString();
        }

        private void ejercicio2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            saveFileDialog1.ShowDialog();
            A1.EliminarPrimos(openFileDialog1.FileName, ref A2, saveFileDialog1.FileName);
        }

        private void ejercicio3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            saveFileDialog1.ShowDialog();
            int n1 = int.Parse(Interaction.InputBox("N1:"));
            int n2 = int.Parse(Interaction.InputBox("N2:"));
            A1.reemolazarNumero(openFileDialog1.FileName, ref A2, saveFileDialog1.FileName, n1, n2);
        }

        private void ejercicio4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            textBox3.Text = A1.ContarDiferentes(openFileDialog1.FileName).ToString();
        }

        private void ejercicio5ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            saveFileDialog1.ShowDialog();

            A1.ElementoFrecuencia(openFileDialog1.FileName, ref A2, saveFileDialog1.FileName);
        }

        private void ejercicio6ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int razon;

            openFileDialog1.ShowDialog();
            saveFileDialog1.ShowDialog();

            razon = int.Parse(Interaction.InputBox("Ingrese la razón:"));

            A1.FrecuenciaRango(openFileDialog1.FileName, ref A2, saveFileDialog1.FileName, razon);
        }

        private void ejercicio7ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();

            int ele = 0;
            int frec = 0;

            A1.MayorFrecuencia(openFileDialog1.FileName,
                               ref ele, ref frec);

            textBox2.Text = "Ele = " + ele;
            textBox3.Text = "Frec = " + frec;
        }

 

        private void ejercicio8ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog guardar2 = new SaveFileDialog();
            SaveFileDialog guardar3 = new SaveFileDialog();

            openFileDialog1.ShowDialog();
            string arch1 = openFileDialog1.FileName;

            saveFileDialog1.ShowDialog();
            string arch2 = saveFileDialog1.FileName;

            guardar2.ShowDialog();
            string arch3 = guardar2.FileName;

            guardar3.ShowDialog();
            string arch4 = guardar3.FileName;

            A1.DividirTres(arch1, ref A2, arch2,
                           ref A3, arch3, ref A4, arch4);
        }

        private void ejercicio9ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            openFileDialog2.ShowDialog();

            OpenFileDialog abrir3 = new OpenFileDialog();
            abrir3.ShowDialog();

            saveFileDialog1.ShowDialog();

            A1.UnionTres(openFileDialog1.FileName, ref A2, openFileDialog2.FileName,
                        ref A3, abrir3.FileName, ref A4, saveFileDialog1.FileName);
        }

        private void ejercicio10ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();

            A1.InvertirMismoArchivo(openFileDialog1.FileName);
        }

        // examen simulacro

        private void ejercicio1ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            string narch1 = openFileDialog1.FileName;

            saveFileDialog1.ShowDialog();
            string narchU = saveFileDialog1.FileName;

            saveFileDialog1.ShowDialog();
            string narchR = saveFileDialog1.FileName;

            A1.Ejer1EXAMEN(narch1, narchU, narchR, ref A2, ref A3);
        }

    }
}
