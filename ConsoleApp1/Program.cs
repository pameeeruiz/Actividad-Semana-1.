using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        //Gutierrez Ruiz Evelyn Pamela
        static void Main(string[] args)
        {
            while (true)
               
            {
                Console.WriteLine("--------");
                Console.WriteLine("Ejericio 1. mayor o menor");
                Console.WriteLine("Ejercicio 2. tabla de multipicar");
                Console.WriteLine("Ejercicio 3. contador de pares");
                Console.WriteLine("-----------");
                int opc =Convert.ToInt32(Console.ReadLine());
                switch (opc)
                {
                    case 1:
                        Console.WriteLine("Dame primer numero:");
                        int numero = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Dame segundo numero:");
                        int numero2 = Convert.ToInt32(Console.ReadLine());

                        if (numero < numero2)
                        {
                            Console.WriteLine(" el segundo es mayor ");
                        }

                        else if (numero > numero2)
                        {
                            Console.WriteLine(" el primer es mayor");
                        }

                        else
                        {
                            Console.WriteLine(" son iguales");
                        }
                        break;
                    case 2:
                        Console.WriteLine(" tabla de multiplicar de:");
                        int tabla = Convert.ToInt32(Console.ReadLine());
                        for (int i = 1; i <= 10; i++)
                        {
                            Console.WriteLine($"{i} * {tabla}={i * tabla}");
                        }
                        break ;
                    case 3:
                        int numer = 1;
                        int suma = 0;
                        while (numer <= 20)
                        {
                            if (numer % 2 == 0)
                            {
                                Console.WriteLine(numer);
                                suma += numer ;
                            }
                            numer++;

                        }
                        Console.WriteLine($" la suma es:{suma}");
                        break ;
                }
            }
        }
    
    }
}
