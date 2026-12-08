using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arch_repechaje_226_si
{
    class Vector
    {

        private int n;
        private int[] v;
        const int MAX = 101;

        public Vector()
        {
            n = 0;
            v = new int[MAX];
        }

        public void Cargar(int tam, int a, int b)
        {
            Random r;
            r = new Random();
            n = tam;
            for (int i = 1; i <= n; i++)
            {
                v[i] = r.Next(a, b + 1);
            }
        }

        public void CargarManual(int ele)
        {
            n++;
            v[n] = ele;
        }

        public string Descargar()
        {
            string res = "";
            for (int i = 1; i <= n; i++)
            {
                res += v[i] + "   ";
            }
            return res;
        }

        public void GrabarVector(string NArch1)
        {
            ArchSec A1;
            A1 = new ArchSec();
            A1.Abrir_Grabar(NArch1);
            for (int i = 1; i <= n; i++)
                A1.Grabar(v[i]);
            A1.Cerrar_Grabar();
        }

        public void LeerVector(string NArch1)
        {
            n = 0;
            ArchSec A1;
            A1 = new ArchSec();
            A1.Abrir_Leer(NArch1);
            while (!A1.VerifiFin())
            {
                n++;
                v[n] = A1.Leer();
            }
            A1.Cerrar_Leer();
        }

        public void cargarRandomOrdenado(int nu, int a, int b)
        {
            n = nu;
            Random r = new Random();
            int[] numerosAleatorios = new int[n];
            for (int i = 0; i < n; i++)
            {
                numerosAleatorios[i] = r.Next(a, b);
            }
            Array.Sort(numerosAleatorios);
            for (int i = 1; i <= n; i++)
            {
                v[i] = numerosAleatorios[i - 1];
            }
        }


    }
}
