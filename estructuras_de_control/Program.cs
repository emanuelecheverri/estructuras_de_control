using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace estructuras_de_control
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ejercicio 1
            //Console.WriteLine("Ingrece un numero");
            //int numero = int.Parse(Console.ReadLine());

            //if (numero % 2 == 0)
            //{
            //    Console.WriteLine("El numero" + numero + " es par");
            //}
            //else
            //{
            //    Console.WriteLine($"El numero {numero} es impar");
            //Ejercicio 2
            //float nota_Uno = 0f;
            //float nota_Dos = 0f;
            //float nota_Tres = 0f;
            //float promedio = 0f;
            //int contador = 1;

            //while (contador < 4)
            //{
            //    try
            //    {
            //        Console.WriteLine($"Ingre la nota numero {contador}");
            //        float nota = float.Parse(Console.ReadLine());

            //        if (nota >= 0 && nota <= 5)
            //        {
            //            if (contador == 1)
            //            {
            //                nota_Uno = nota;
            //            }
            //            else if (contador == 2)
            //            {
            //                nota_Dos = nota;
            //            }
            //            else
            //            {
            //                nota_Tres = nota;
            //            }
            //            contador++;
            //        }
            //        else
            //        {
            //            Console.WriteLine("La nota ingresada no es valida, ingrese una nota entre 0 y 5");
            //        }
            //    }
            //    catch (FormatException)
            //    {
            //        Console.WriteLine("El valor ingresado no es un numero valido, intente de nuevo");
            //        continue;
            //    }

            //}
            //promedio = (nota_Uno * 30f + nota_Dos * 20f + nota_Tres * 50f) / 100f;
            //Console.WriteLine($"El promedio final es: {promedio} ");
            //Ejercicio 3
            float precio;
            Console.WriteLine("Ingrese el precio del producto");
            precio = float.Parse(Console.ReadLine());
            if (precio >= 100000)
            {
                precio *= 0.8F;
                Console.WriteLine($"${precio} es el valor del producto despues de aplicar el decuanto");
            }
            else 
            {
                Console.WriteLine($"Su producto no aplica para descuento, Precio ${precio}.");
            }
        }
    }
}

