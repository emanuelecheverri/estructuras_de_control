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
            // float precio;
            // Console.WriteLine("Ingrese el precio del producto");
            // precio = float.Parse(Console.ReadLine());
            // if (precio >= 100000)
            // {
            //     precio *= 0.8F;
            //     Console.WriteLine($"${precio} es el valor del producto despues de aplicar el decuanto");
            // }
            // else 
            // {
            //     Console.WriteLine($"Su producto no aplica para descuento, Precio ${precio}.");

            //Taller
            //Un estudiante realiza un préstamo a un plazo de 5 años, donde la tasa fija de interés es
            //del 5 % anual, se debe solicitar el monto del préstamo y se desea calcular la siguiente
            //información.
            //• Cuanto dinero se ha pagado de intereses en un año.
            //• Cuanto dinero se ha pagado de intereses en el tercer trimestre del año.
            //• Cuanto dinero se ha pagado de intereses en el primer mes.
            //• Cuanto dinero se paga en total del préstamo solicitado incluyendo intereses.
            
            //Console.WriteLine("Ingrese el monto del préstamo:");
            //float montoPrestamo = float.Parse(Console.ReadLine());
            //float tasaInteresAnual = montoPrestamo * 0.05f;
            //float tasaInteresTrimestral = tasaInteresAnual / 4;
            //float tasaInteresTercerTrimestre = tasaInteresTrimestral * 3;
            //float tasaInteresMensual = tasaInteresAnual / 12;
            //float totalprestamo = montoPrestamo + (tasaInteresAnual * 5);
            
            //Console.WriteLine($"El dinero pagado en intereses en un año es: {tasaInteresAnual} El dinero pagado en intereses en el tercer trimestre del año es: {tasaInteresTercerTrimestre} El dinero pagado en intereces en el primer mes es: {tasaInteresMensual} El total a pagar del prestamo es: {totalprestamo}");
            
            //2.Desarrollar un algoritmo que permita generar la colilla de pago de los empleados de una
            //empresa.La colilla debe mostrar:
            //● El Salario del Empleado
            //● El Valor de Ahorro mensual programado.
            //● La suma a deducir por aporte a la Salud(EPS) 12,5 %
            //● La suma a deducir por aporte al Fondo de Pensiones 16 %
            //● Total a Recibir
            //● Toda la información que debe proveer el usuario del programa es el Salario del
            //Empleado y el Valor de Ahorro mensual programado. El programa debe calcular y
            //devolver el resto de los datos.
            
            //Console.WriteLine("Cuanto es el Salario del Empleado: ");
            //float salarioEmpleado = float.Parse(Console.ReadLine());
            
            //Console.WriteLine("Cuanto es el Valor de Ahorro Mensual que Deseas Realizar: ");
            //float ahorroMensual = float.Parse(Console.ReadLine());
            
            //float aporteSalud = 0.125f * salarioEmpleado;
            //float fondoPension = 0.16f * salarioEmpleado;
            //float resultadoaRecibir = aporteSalud + fondoPension + salarioEmpleado;
            //float resultadoAhorroMensual = (ahorroMensual * 12);
            //float resultadoTotal = resultadoaRecibir - resultadoAhorroMensual;
            
            //Console.WriteLine($"Aporte de Salud: {aporteSalud}");
            //Console.WriteLine($"Fondo de Pension: {fondoPension}");
            //Console.WriteLine($"Total a Recibir con Aportes: {resultadoaRecibir}");
            //Console.WriteLine($"Resultado Ahorro Mensual: {ahorroMensual}, Resultado Ahorro Mensual (Anual): {resultadoAhorroMensual}");
            //Console.WriteLine($"Resultado Total Descontando el Ahorro Mensual (Anual): {resultadoTotal}"); */
            }
        }
    }
}

