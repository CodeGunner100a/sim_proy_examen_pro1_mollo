using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arch_repechaje_226_si
{
    class NEnt
    {

        private int n;

        public NEnt()
        {
            n = 0;
        }


        public void Cargar(int dato)
        {
            n = dato;
        }

        public void Cargar(int a, int b)
        {
            Random r;
            r = new Random();
            n = r.Next(a, b + 1);
        }

        public int Descargar()
        {
            return n;
        }
        public double Factorial()
        {
            double f = 1;

            for (int i = 1; i <= n; i++)
            {
                f = f * i;
            }

            return f;
        }

        public bool EsPrimo()
        {
            int c = 0;

            for (int i = 1; i <= n; i++)
            {
                if (n % i == 0)
                {
                    c++;
                }
            }

            return c == 2;
        }

    }
}
