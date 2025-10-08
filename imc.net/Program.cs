using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace imc.net
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("IMC en consola");
            Console.WriteLine("Ingresa tu peso (KG)");
            double Peso = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingresa tu altura (M)");
            double altura = Convert.ToDouble(Console.ReadLine());
                switch (Imc(Peso, altura))
            {
                case 1:
                    Console.WriteLine("Bajo peso");
                    break;
                case 2:
                    Console.WriteLine("Peso Normal");
                    break;
                case 3:
                    Console.WriteLine("Sobrepeso");
                    break;
                case 4:
                    Console.WriteLine("Obesidad");
                    break;
                case 5:
                    Console.WriteLine("Valor desconocido");
                    break;

            }


        }
        static public int Imc(double a, double b)
        {
            double imc = a / Math.Pow(b, 2);


            if (imc <= 18.5)
            {
                return 1;
            }
            else if (imc <= 24.9)
            {
                return 2;

            }
            else if (imc <= 29.9)
            {
                return 3;

            }
            else if (imc >= 30)
            {
                return 4;

            }
            else
            {
                return 5;
            }
        }

    }

}
