using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Dado un número que varíe en el rango de 1 a 12, mostrar el nombre del mes al que representa e indicar el número de
            //días de éste.

            //ENTRADA
            int NumeroMes=4; // 4
            //PROCESO
            switch (NumeroMes)
            {
                case 1://1= enero
                    Console.WriteLine("Enero: "+DateTime.DaysInMonth(2025,NumeroMes));
                    break;
                case 2://2=febrero
                    Console.WriteLine("Febrero: " + DateTime.DaysInMonth(2025, NumeroMes));
                    break;
                case 3://2=Marzo
                    Console.WriteLine("Marzo: " + DateTime.DaysInMonth(2025, NumeroMes));
                    break;
                //COMPLETAR
                default://mes invalido! ALTERNATIVO
                    break;
            }
            Console.ReadKey();

            //SALIDA
        }
    }
}
