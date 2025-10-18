using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forçando_Exceção
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Escreva um numero positivo:");
                int numero = Convert.ToInt32(Console.ReadLine());
                if(numero < 0)
                {
                    throw new Exception("O numero " + numero + " é menor que zero");
                }
                else
                {
                    Console.WriteLine("Você digitou o numero " + numero);   
                }

                    // É assim que agnto força uma exceção
                  //  throw new Exception("Minha primeira exceção");
            }
            catch (Exception ex)  //aqui eu to puxando aql throw que eu forcei la em cima
            {
                Console.WriteLine("Exceção: " + ex.Message);


            }
            finally
            {
                Console.WriteLine("Pressione 1 para repetir o processo ou qualquer outra tecla para fechar o programa");
                int i = Convert.ToInt32(Console.ReadLine());

                if(i == 1)
                {
                    Main(args); //chamando o proprio metodo main para repetir o processo
                }
                else 
                {                     
                    Console.WriteLine("\nPrograma finalizado");

                }

            }



        }
    }
}