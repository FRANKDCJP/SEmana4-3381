using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JPS4_3381
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Elabore un programa que calcule el IMC(índice de masa corporal) dados
            //el peso y la altura y determine si es o no óptimo para su salud; según la
            //interpretación del IMC es óptimo SI se encuentra entre 20 y 25.

            //ENTRADA (variables)
            float altura,peso,IMC;  //1.79  87.3
            Console.WriteLine("ingrese su altura (1.80)cm: ");    //imprimir indicacion
           altura =float.Parse(Console.ReadLine());//leer consola.
            Console.WriteLine("ingrese su peso (80.9)Kl.");
            peso =float.Parse(Console.ReadLine());

            //PROCESO (logica)           
            //CALCULAR EL IMC = peso / (altura*altura)
           // IMC = peso/(altura*altura);
            IMC = peso /(float)Math.Pow(altura,2);
            if (IMC>25)//true = Sobrepeso
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Tienes Sobre Peso!");
                Console.ForegroundColor = ConsoleColor.White;
            }
            //entre 20 y 25 ,Peso saludable
            else if (IMC>20 & IMC<=25) //& = y
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Peso saludable !");
                Console.ForegroundColor = ConsoleColor.White;
            }
            else//<20 , Bajo peso
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("Bajo Peso");
                Console.ForegroundColor = ConsoleColor.White;
            }


            //SALIDA (mostrar resultados)
            Console.WriteLine("tu IMC es:" + IMC);
        }
    }
}
