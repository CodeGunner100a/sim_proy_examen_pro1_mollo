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

    
        public double Media(string NArch1)
        {
            int s = 0;  
            int n = 0;  
            Abrir_Leer(NArch1);
            while (!VerifiFin()) 
            {
                dato = Leer();  
                s = s + dato;  
                n++;  
            }
            Cerrar_Leer();
            return s / (double)n; 
        }

       
        public int Mayor(string NArch1)
        {
            Abrir_Leer(NArch1);
            int may = Leer();  
            while (!VerifiFin())
            {
                dato = Leer();   
                if (dato > may)  
                    may = dato;  
            }
            Cerrar_Leer();
            return may;
        }

    
        public void CargarFibonacci(string NArch1, int n) 
        {
        
            int x, y, z;
            x = -1;
            y = 1;
            Abrir_Grabar(NArch1);
            for (int i = 1; i <= n; i++)
            {
                z = x + y;
                Grabar(z); 
                x = y;
                y = z;
            }
            Cerrar_Grabar();
        }

   
        public void CargarNotas(string NArch1, int n)  
        {
            Random r = new Random();
            Abrir_Grabar(NArch1);
            for (int i = 1; i <= n; i++)
            {
                int nota = r.Next(1, 101); 
                Grabar(nota); 
            }
            Cerrar_Grabar();
        }
        

        public void SeleccionarAprobados(string NArch1, ref ArchSec A2, string NArch2)
        {
            Abrir_Leer(NArch1);
            A2.Abrir_Grabar(NArch2);
            while (!VerifiFin())
            {
                dato = Leer(); 
                if (dato > 50)
                    A2.Grabar(dato); 
            }
            Cerrar_Leer();
            A2.Cerrar_Grabar();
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

       
        public int BusquedaBinaria(string NArch1, int dato1)
        {
            int izq, der, med, pos;
            Abrir_Leer(NArch1);
            izq = 1; 
            der = Tamaño(); 
            pos = -1;  
            while (izq <= der && pos == -1) 
            {
                med = (izq + der) / 2; 
                dato = LeerR(med); 
                if (dato1 == dato) 
                    pos = med;
                else 
                {
                    if (dato > dato1)  
                        der = med - 1; 
                    else
                        izq = med + 1; 
                }
            }
            Cerrar_Leer();
            return pos;
        }


        public void InvertirArh(string NArch1, ref ArchSec A2, string NArch2)
        {
            int dato;
            Abrir_Leer(NArch1);
            A2.Abrir_Grabar(NArch2);
            for (int p = Tamaño(); p >= 1; p--)
            {
                dato = LeerR(p); 
                A2.Grabar(dato); 
            }
            Cerrar_Leer();
            A2.Cerrar_Grabar();
        }
   
        public void Union(string NArch1, ref ArchSec A2, string NArch2, ref ArchSec A3, string NArch3)
        {
            int dato1 = 0;
            int dato2 = 0;
            Abrir_Leer(NArch1);
            A2.Abrir_Leer(NArch2);
            A3.Abrir_Grabar(NArch3);
            bool b1 = false; bool b2 = false; bool b = true;
            while (b)
            {
                if (!b1)  
                {
                    if (!VerifiFin())  
                    {
                        dato1 = Leer();  
                        b1 = true;  
                    }
                }

                if (!b2)  
                {
                    if (!A2.VerifiFin())  
                    {
                        dato2 = A2.Leer();  
                        b2 = true;  
                    }
                }

                if (b1 && b2) 
                {
                    if (dato1 < dato2) 
                    {
                        A3.Grabar(dato1);  
                        b1 = false;  
                    }
                    else
                    {
                        A3.Grabar(dato2); 
                        b2 = false;  
                    }
                }
                else
                    b = false;  
            }
            while (b1)  
            {
                A3.Grabar(dato1);  

                if (!VerifiFin())  
                    dato1 = Leer(); 
                else
                    b1 = false;  
            }
            while (b2)  
            {
                A3.Grabar(dato2);  

                if (!A2.VerifiFin())  
                    dato2 = A2.Leer();  
                else
                    b2 = false;  
            }
            Cerrar_Leer();
            A2.Cerrar_Leer();
            A3.Cerrar_Grabar();
        }


        //  Ejer1


        public double acumularSerieFib(string NArch1)
        {
            NEnt na = new NEnt();
            Abrir_Leer(NArch1);
            double acum = 0;
            int numerador = 1;
            while (!VerifiFin())
            {
                dato = Leer();
                na.Cargar(dato);

                if (numerador % 2 == 1)
                {
                    acum = acum + numerador / na.Factorial();
                    numerador++;
                }
                else
                {
                    acum = acum - numerador / na.Factorial();
                    numerador++;
                }
            }
            Cerrar_Leer();
            return acum;
        }

        // Ejercicio 2
        public void EliminarPrimos(string NArch1, ref ArchSec A2, string NArch2)
        {
            NEnt na = new NEnt();

            Abrir_Leer(NArch1);
            A2.Abrir_Grabar(NArch2);

            while (!VerifiFin())
            {
                dato = Leer();

                na.Cargar(dato);

                if (!na.EsPrimo())
                {
                    A2.Grabar(dato);
                }
            }

            Cerrar_Leer();
            A2.Cerrar_Grabar();
        }

        // Ejercicio 3

        public void reemolazarNumero(string NArch1, ref ArchSec A2, string NArch2, int n1, int n2)
        {
            Abrir_Leer(NArch1);
            A2.Abrir_Grabar(NArch2);

            while (!VerifiFin())
            {
                dato = Leer();

                if (dato == n1)
                {
                    A2.Grabar(n2);
                }
                else
                {
                    A2.Grabar(dato);
                }

            }

            Cerrar_Leer();
            A2.Cerrar_Grabar();
        }


        // EJERCICIO 4
        public int ContarDiferentes(string NArch1)
        {
            int nu = 0;
            int anterior, actual;

            Abrir_Leer(NArch1);

            if (!VerifiFin())
            {
                anterior = Leer();
                nu = 1;

                while (!VerifiFin())
                {
                    actual = Leer();

                    if (actual != anterior)
                    {
                        nu++;
                    }

                    anterior = actual;
                }
            }

            Cerrar_Leer();

            return nu;
        }


        // EJERCICIO 5
        public void ElementoFrecuencia(string NArch1, ref ArchSec A2, string NArch2)
        {
            int anterior, actual, frec;

            Abrir_Leer(NArch1);
            A2.Abrir_Grabar(NArch2);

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
                        A2.Grabar(anterior);
                        A2.Grabar(frec);

                        anterior = actual;
                        frec = 1;
                    }
                }

                A2.Grabar(anterior);
                A2.Grabar(frec);
            }

            Cerrar_Leer();
            A2.Cerrar_Grabar();
        }


        // EJERCICIO 6
        public void FrecuenciaRango(string NArch1, ref ArchSec A2, string NArch2, int razon)
        {
            int ri, rf, frec;

            if (razon <= 0)
                return;

            Abrir_Leer(NArch1);
            A2.Abrir_Grabar(NArch2);

            if (!VerifiFin())
            {
                dato = Leer();

                ri = (dato / razon) * razon;
                rf = ri + razon - 1;
                frec = 1;

                while (!VerifiFin())
                {
                    dato = Leer();

                    if (dato >= ri && dato <= rf)
                    {
                        frec++;
                    }
                    else
                    {
                        A2.Grabar(ri);
                        A2.Grabar(rf);
                        A2.Grabar(frec);

                        ri = (dato / razon) * razon;
                        rf = ri + razon - 1;
                        frec = 1;
                    }
                }

                A2.Grabar(ri);
                A2.Grabar(rf);
                A2.Grabar(frec);
            }

            Cerrar_Leer();
            A2.Cerrar_Grabar();
        }



        // EJERCICIO 7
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

        // Ejercicio 8
        public void DividirTres(string NArch1, ref ArchSec A2, string NArch2,
                                ref ArchSec A3, string NArch3,
                                ref ArchSec A4, string NArch4)
        {
            int i = 1;

            Abrir_Leer(NArch1);
            A2.Abrir_Grabar(NArch2);
            A3.Abrir_Grabar(NArch3);
            A4.Abrir_Grabar(NArch4);

            while (!VerifiFin())
            {
                dato = Leer();

                if (i % 3 == 1)
                {
                    A2.Grabar(dato);
                }
                else
                {
                    if (i % 3 == 2)
                    {
                        A3.Grabar(dato);
                    }
                    else
                    {
                        A4.Grabar(dato);
                    }
                }

                i++;
            }

            Cerrar_Leer();
            A2.Cerrar_Grabar();
            A3.Cerrar_Grabar();
            A4.Cerrar_Grabar();
        }



        // EJERCICIO 9
        public void UnionTres(string NArch1,
                      ref ArchSec A2, string NArch2,
                      ref ArchSec A3, string NArch3,
                      ref ArchSec A4, string NArch4)
        {
            int d1 = 0, d2 = 0, d3 = 0;
            int menor;

            bool b1 = false;
            bool b2 = false;
            bool b3 = false;

            Abrir_Leer(NArch1);
            A2.Abrir_Leer(NArch2);
            A3.Abrir_Leer(NArch3);
            A4.Abrir_Grabar(NArch4);

            while (!VerifiFin() || !A2.VerifiFin() || !A3.VerifiFin()
                   || b1 || b2 || b3)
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

                menor = 0;

                if (b1)
                    menor = d1;

                if (b2 && (!b1 || d2 < menor))
                    menor = d2;

                if (b3 && ((!b1 && !b2) || d3 < menor))
                    menor = d3;

                if (b1 && d1 == menor)
                {
                    A4.Grabar(d1);
                    b1 = false;
                }
                else if (b2 && d2 == menor)
                {
                    A4.Grabar(d2);
                    b2 = false;
                }
                else if (b3 && d3 == menor)
                {
                    A4.Grabar(d3);
                    b3 = false;
                }
            }

            Cerrar_Leer();
            A2.Cerrar_Leer();
            A3.Cerrar_Leer();
            A4.Cerrar_Grabar();
        }


        // EJERCICIO 10

  
        public void Abrir_Modificar(string NArch1)
        {
            NArch = NArch1;
            Stream = new FileStream(NArch, FileMode.Open, FileAccess.ReadWrite);
            Reader1 = new BinaryReader(Stream);
            Writer1 = new BinaryWriter(Stream);
        }

  
        public void Cerrar_Modificar()
        {
            Reader1.Close();
            Writer1.Close();
            Stream.Close();
        }


        // EJERCICIO 10
        public void InvertirMismoArchivo(string NArch1)
        {
            int n, dato1, dato2;

            Abrir_Modificar(NArch1);

            n = Tamaño();

            for (int i = 1; i <= n / 2; i++)
            {
                dato1 = LeerR(i);
                dato2 = LeerR(n - i + 1);

                GrabarR(i, dato2);
                GrabarR(n - i + 1, dato1);
            }

            Cerrar_Modificar();
        }

        //examen
        // EJERCICIO 8 (sin vectores) - Separar en archivo de únicos y archivo de repetidos
        //Requiere archivo ya ordenado ascendentemente
        //Ejemplo: 1 1 2 3 3 4  =>  unicos: 2 4   repetidos: 1 1 3 3
  
        public void Ejer1EXAMEN(string NArch1, string NArchU, string NArchR,
                          ref ArchSec A2, ref ArchSec A3)
        {
            int anterior, actual;
            int cont, i;

            Abrir_Leer(NArch1);
            A2.Abrir_Grabar(NArchU);
            A3.Abrir_Grabar(NArchR);

            if (!VerifiFin())
            {
                anterior = Leer();
                cont = 1;

                while (!VerifiFin())
                {
                    actual = Leer();

                    if (actual == anterior)
                    {
                        cont++;
                    }
                    else
                    {
                        if (cont == 1)
                            A2.Grabar(anterior);
                        else
                        {
                            for (i = 1; i <= cont; i++)
                                A3.Grabar(anterior);
                        }

                        anterior = actual;
                        cont = 1;
                    }
                }

                if (cont == 1)
                    A2.Grabar(anterior);
                else
                {
                    for (i = 1; i <= cont; i++)
                        A3.Grabar(anterior);
                }
            }

            Cerrar_Leer();
            A2.Cerrar_Grabar();
            A3.Cerrar_Grabar();
        }

    }
}
