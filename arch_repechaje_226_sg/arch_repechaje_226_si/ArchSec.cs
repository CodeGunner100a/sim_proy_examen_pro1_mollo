using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace arch_repechaje_226_si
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







        //examen
        //ejercicio 1

        public void MayorFrecuencia(string NArch1, ref int ele, ref int frec)
        {
            int anterior, actual;
            int mayFrec = 0;

            ele = 0;
            frec = 0;

            Abrir_Leer(NArch1);

            if (!VerifiFin())
            {
                anterior = Leer();
                frec = 1;
                mayFrec = 1;
                ele = anterior;

                while (!VerifiFin())
                {
                    actual = Leer();

                    if (actual == anterior)
                    {
                        frec++;
                    }
                    else
                    {
                        if (frec > mayFrec)
                        {
                            mayFrec = frec;
                            ele = anterior;
                        }

                        anterior = actual;
                        frec = 1;
                    }
                }

                if (frec > mayFrec)
                {
                    mayFrec = frec;
                    ele = anterior;
                }

                frec = mayFrec;
            }

            Cerrar_Leer();
        }

        //ejercicio 2

       
        public void IntercambiarPares(string NArch1)
        {
            int i, j, x, y;

            Abrir_Modificar(NArch1);

            i = 1;
            j = Tamaño();

            while (i < j)
            {
                x = LeerR(i);

                while (i < j && x % 2 != 0)
                {
                    i++;
                    x = LeerR(i);
                }

                y = LeerR(j);

                while (i < j && y % 2 != 0)
                {
                    j--;
                    y = LeerR(j);
                }

                if (i < j)
                {
                    GrabarR(i, y);
                    GrabarR(j, x);

                    i++;
                    j--;
                }
            }

            Cerrar_Modificar();
        }

        public void Abrir_Modificar(string NArch1)
        {
            NArch = NArch1;
            Stream = new FileStream(NArch, FileMode.Open, FileAccess.ReadWrite);
            Reader1 = new BinaryReader(Stream, Encoding.UTF8, true);
            Writer1 = new BinaryWriter(Stream, Encoding.UTF8, true);
        }

        public void Cerrar_Modificar()
        {
            Writer1.Flush();
            Reader1.Close();
            Writer1.Close();
            Stream.Close();
        }

    }
}
