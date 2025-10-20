using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание5
{
    internal class Class1
    {
        public class Pet
        {
            
            private string name;
            private int energy;

           
            public string Name
            {
                get { return name; }
                set { name = value; }
            }

          
            public int Energy
            {
                get { return energy; }
                set
                {
                    if (value >= 0 && value <= 100)
                    {
                        energy = value;
                    }
                    else
                    {
                        Console.WriteLine("Энергия должна быть от 0 до 100!");
                        energy = 0;
                    }
                }
            }

           
            public Pet(string name, int energy)
            {
                Name = name;
                Energy = energy;
            }

          
            public void Play()
            {
                energy = Math.Max(0, energy - 20);
                Console.WriteLine($"{Name} играет, энергия: {Energy}.");
            }

            
            public void Rest()
            {
                energy = Math.Min(100, energy + 30);
                Console.WriteLine($"{Name} отдыхает, энергия: {Energy}.");
            }
        }

    }
}
