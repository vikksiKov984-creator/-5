using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Задание5.Class1;

namespace Задание5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pet pet = new Pet("Рекс", 80);

           
            pet.Play();

            
            pet.Rest();

            
            pet.Energy = 150;

          
            pet.Play();
        }
    }
}
    