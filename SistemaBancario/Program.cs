using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBancario
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;
            CuentaBancaria Usuario = new CuentaBancaria(0);
            do {
                Console.WriteLine("Mi banco");
                Console.WriteLine("Ingrese opciones: \n1-Ingresar Saldo \n2-Ver Saldo. \n3-Retirar saldo \n0-Salir");
                if(!int.TryParse(Console.ReadLine(),out numero))continue;

                switch(numero)
                {
                    case 1:
                        Console.Write("Monto a ingresar: ");
                        decimal ingreso = decimal.Parse(Console.ReadLine());
                        Usuario.IngresoSaldo(ingreso); // Pasamos el dato
                        break;
                    case 2:
                        Console.WriteLine($"Saldo actual: {Usuario.GetSaldo}");
                        break;
                    case 3:
                        Console.Write("Monto a retirar: ");
                        decimal retiro = decimal.Parse(Console.ReadLine());
                        Usuario.RetiroSaldo(retiro); // Pasamos el dato
                        break;
                }
            } while (numero!=0);

        }
    }
}
