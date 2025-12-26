using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBancario
{
    internal class CuentaBancaria
    {
        private decimal _saldo;

        //Constructor
        public CuentaBancaria(decimal saldoInicial)
        {
            _saldo = saldoInicial < 0 ? 0 : saldoInicial;
        }
        //get
        public decimal GetSaldo =>_saldo;

        //Metodo para ingreso de dinero
        public void IngresoSaldo(decimal cantidad)
        {
            if (cantidad > 0)
            {
                _saldo += cantidad;
                Console.WriteLine($"Deposito exitoso. Nuevo saldo: {_saldo}");
            }
            else 
            {
                Console.WriteLine("La cantidad debe ser positiva");
            }

        }

        //Metodo para retiro

        public void RetiroSaldo(decimal cantidad)
        {
            if (cantidad <= 0)
            {
                Console.WriteLine("Cantidad no valida");
            }
            else if (cantidad > _saldo)
            {
                Console.WriteLine($"Fondos insuficientes.Saldo disponible:{_saldo}");
            }
            else
            {
                _saldo -= cantidad;
                Console.WriteLine($"Retiro con exito.Nuevo saldo: {_saldo}");
            }

        }

        //Metodo para mostrar el saldo

        public void SaldoDisponible()
        {
            Console.WriteLine($"El saldo disponible es: {_saldo}");
        }
    }
}
