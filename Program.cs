using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tp1_c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombres;
            double nota1, nota2, nota3, promedio;

            Console.WriteLine("Ingrese su nombre: ");

            nombres = (Console.ReadLine());

            Console.WriteLine("Ingrese su primera nota: ");
            nota1 = double.Parse(Console.ReadLine());
            while (nota1 < 0 || nota1 > 10)
            {
                Console.WriteLine("Nota no válida. Ingrese una nota entre 0 y 10: ");
                nota1 = double.Parse(Console.ReadLine());
            }

            Console.WriteLine("Ingrese su segunda nota: ");
            nota2 = double.Parse(Console.ReadLine());
            while (nota2 < 0 || nota2 > 10)
            {
                Console.WriteLine("Nota no válida. Ingrese una nota entre 0 y 10: ");
                nota2 = double.Parse(Console.ReadLine());
            }

            Console.WriteLine("Ingrese su tercera nota: ");
            nota3 = double.Parse(Console.ReadLine());
            while (nota3 < 0 || nota3 > 10)
            {
                Console.WriteLine("Nota no válida. Ingrese una nota entre 0 y 10: ");
                nota3 = double.Parse(Console.ReadLine());
            }

            promedio = (nota1 + nota2 + nota3) / 3;

            Console.WriteLine($"El promedio de {nombres} es: {promedio:F2}");

            if 
                (promedio >= 6)
                Console.WriteLine( "APROBADO");
            else
                Console.WriteLine("DESAPROBADO");

           
        }
    }
}
