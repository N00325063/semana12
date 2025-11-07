using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BURBUJA;
namespace SEMANA12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CLASE_BURBUJA OD= new CLASE_BURBUJA();
            OD.mostrar();
            Console.WriteLine("elementos ordenados" );
            OD.ordenarburbuja();
            OD.mostrar();
        }
    }
}
