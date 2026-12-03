using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace archivos_codegunner226
{
    class ArchSec
    {
        private string NArch;
        private int dato;

        private FileStream Stream;
        private BinaryWriter Writer1;
        private BinaryReader Reader1;

        public ArchSec()
        {
            NArch = "";
            dato = 0;
        }

        public void Abrir_Grabar(string NArch1)
        {
            NArch = NArch1;
            Stream = new FileStream(NArch, FileMode.CreateNew, FileAccess.Write);
            Writer1 = new BinaryWriter(Stream);
        }

        public void Grabar(int dato1)
        {
            dato = dato1;
            Writer1.Write(dato);
        }

        public void Cerrar_Grabar()
        {
            Writer1.Close();
            Stream.Close();
        }

        public void Abrir_Leer(string NArch1)
        {
            NArch = NArch1;
            Stream = new FileStream(NArch, FileMode.Open, FileAccess.Read);
            Reader1 = new BinaryReader(Stream);
        }

        public int Leer()
        {
            dato = Reader1.ReadInt32();
            return dato;
        }

        public void Cerrar_Leer()
        {
            Reader1.Close();
            Stream.Close();
        }


        public bool VerifiFin()
        {
            return Stream.Position == Stream.Length;
        }


        public string Descargar(string NArch1)
        {
            string res = "";
            Abrir_Leer(NArch1);
            while (!VerifiFin())
            {
                dato = Leer();
                res += dato + " | ";
            }
            Cerrar_Leer();
            return res;
        }


       



        public int LeerR(int m)
        {
            int p;
            p = (m - 1) * 4;
            Stream.Seek(p, SeekOrigin.Begin);
            dato = Reader1.ReadInt32();
            return dato;
        }



        public void GrabarR(int m, int dato1)
        {
            int p;
            p = (m - 1) * 4;
            Stream.Seek(p, SeekOrigin.Begin);
            Writer1.Write(dato1);
        }


        public int Tamaño()
        {
            return (int)Stream.Length / 4;
        }


       


        // Ejercicio 1


       

        // Ejercicio 2
        
        // Ejercicio 3

       

        // EJERCICIO 4
      

        // EJERCICIO 5
       


        // EJERCICIO 6
      



        // EJERCICIO 7
      

        // Ejercicio 8
       


        // EJERCICIO 9
       


        // EJERCICIO 10


       

        //examen
        //ejercicio 1
        // EJERCICIO 1: Crear archivo de elementos pares y frecuencias
        public void ParesFrecuencia(string NArch1,
                                    ref ArchSec A2, string NArch2,
                                    ref ArchSec A3, string NArch3)
        {
            int anterior, actual, frec;

            Abrir_Leer(NArch1);
            A2.Abrir_Grabar(NArch2);
            A3.Abrir_Grabar(NArch3);

            if (!VerifiFin())
            {
                anterior = Leer();
                frec = 1;

                while (!VerifiFin())
                {
                    actual = Leer();

                    if (actual == anterior)
                    {
                        frec++;
                    }
                    else
                    {
                        if (anterior % 2 == 0)
                        {
                            A2.Grabar(anterior);
                            A3.Grabar(frec);
                        }

                        anterior = actual;
                        frec = 1;
                    }
                }

                if (anterior % 2 == 0)
                {
                    A2.Grabar(anterior);
                    A3.Grabar(frec);
                }
            }

            Cerrar_Leer();
            A2.Cerrar_Grabar();
            A3.Cerrar_Grabar();
        }

        //ejercicio 2

        // EJERCICIO 2: Unir cuatro archivos ordenados
        public void UnionCuatro(string NArch1,
                                ref ArchSec A2, string NArch2,
                                ref ArchSec A3, string NArch3,
                                ref ArchSec A4, string NArch4,
                                ref ArchSec A5, string NArch5)
        {
            int d1 = 0, d2 = 0, d3 = 0, d4 = 0;
            int menor;

            bool b1 = false, b2 = false, b3 = false, b4 = false;

            Abrir_Leer(NArch1);
            A2.Abrir_Leer(NArch2);
            A3.Abrir_Leer(NArch3);
            A4.Abrir_Leer(NArch4);
            A5.Abrir_Grabar(NArch5);

            while (true)
            {
                if (!b1 && !VerifiFin())
                {
                    d1 = Leer();
                    b1 = true;
                }

                if (!b2 && !A2.VerifiFin())
                {
                    d2 = A2.Leer();
                    b2 = true;
                }

                if (!b3 && !A3.VerifiFin())
                {
                    d3 = A3.Leer();
                    b3 = true;
                }

                if (!b4 && !A4.VerifiFin())
                {
                    d4 = A4.Leer();
                    b4 = true;
                }

                if (!b1 && !b2 && !b3 && !b4)
                    break;

                if (b1)
                    menor = d1;
                else if (b2)
                    menor = d2;
                else if (b3)
                    menor = d3;
                else
                    menor = d4;

                if (b2 && d2 < menor)
                    menor = d2;

                if (b3 && d3 < menor)
                    menor = d3;

                if (b4 && d4 < menor)
                    menor = d4;

                if (b1 && d1 == menor)
                {
                    A5.Grabar(d1);
                    b1 = false;
                }
                else if (b2 && d2 == menor)
                {
                    A5.Grabar(d2);
                    b2 = false;
                }
                else if (b3 && d3 == menor)
                {
                    A5.Grabar(d3);
                    b3 = false;
                }
                else if (b4 && d4 == menor)
                {
                    A5.Grabar(d4);
                    b4 = false;
                }
            }

            Cerrar_Leer();
            A2.Cerrar_Leer();
            A3.Cerrar_Leer();
            A4.Cerrar_Leer();
            A5.Cerrar_Grabar();
        }

    }
}
