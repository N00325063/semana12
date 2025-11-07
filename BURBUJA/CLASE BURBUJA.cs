using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BURBUJA
{
    public class CLASE_BURBUJA
    {
        int[] Vnumeros = { 7, 10, 30,27,37 };
                        //  0   1  2  3  4
        public void mostrar()
        {
             for (int i = 0; i < Vnumeros.Length; i++)
             { Console.WriteLine(Vnumeros[i]); }

        }
        public void ordenarburbuja() 
        { 
            for (int i = 0;i < Vnumeros.Length; i++)
            {
                for (int j = 0; j < Vnumeros.Length-1; j++)
                {
                    if (Vnumeros[j]< Vnumeros[j+1]) 
                    { 
                     int sillitaAUXILIAR = Vnumeros[j];
                        Vnumeros[j] = Vnumeros[j+1];
                        Vnumeros[j+1]= sillitaAUXILIAR;
                    
                    }
                }
            }

        }


    }
}
