using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3382
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Pedir codigo, nombres y edad
            //de una alumno y mostrarlo en la pantalla
            //ademas mostrar en que año nacio

            //Entrada (Definir las variables)
            string codigo;  //N00123123 a-z o numeros "#!"#
            string nombres; // "Victor Manuel"
            string apellidos;
            int edad;       //18
            float estatura; //1.70
            int anioNacimiento;  //float 6 - 9 decimales desde el punto 23123
                            //double 15-17 decimales desde el punto 23123123123123.12345678901234567
                            //decimal 28-29 decimales desde el punto
            //Proceso (Logica)
            Console.WriteLine("Ingrese su codigo: ");
            codigo= Console.ReadLine();
            Console.WriteLine("Ingrese su nombres: ");
            nombres = Console.ReadLine();
            Console.WriteLine("Ingrese sus apellidos: ");
            apellidos = Console.ReadLine();
            Console.WriteLine("Ingrese su edad: ");
            edad =int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese su estatura: ");
            estatura =float.Parse(Console.ReadLine());

            anioNacimiento = 2025 - edad;



            //Salida (Imprimir el resultado)
            Console.WriteLine("Bienvenido!");
            Console.Beep(600,700);
            Console.Beep(1200,900);
            Console.Beep(1500,900);
            Console.WriteLine(nombres+" tu edad es: "+ edad);
            Console.WriteLine("Tus apellidos son: "+ apellidos);
            Console.WriteLine("Tu estatura es: " + estatura);
            Console.WriteLine("Tu año de nacimiento es: "+ anioNacimiento);

        }
    }
}
