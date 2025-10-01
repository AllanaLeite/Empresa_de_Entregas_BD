using Empresa_de_Entregas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmpresaDeEncomendas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SISTEMA EMPRESA DE ENCOMENDAS");

            // Instancia o menu principal
            ControlMenu menu = new ControlMenu();

            // Executa o menu
            menu.Menu();

            Console.WriteLine("Programa finalizado. Obrigado por usar o sistema!");
        }
    }
}

