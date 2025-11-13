using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Pet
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
                if (value > 0 && value < 101)
                {
                    energy = value;
                }
                else
                {
                    Console.WriteLine("Энергия должна быть от 0 до 100");
                }
            }
        }

        public Pet(string PetName, int PetEnergy)
        {
            Name = PetName;
            Energy = PetEnergy;
        }

        public void Play()
        {
            if (Energy >= 20)
            {
                Energy = Energy - 20;
                Console.WriteLine($"{Name} играет, энергия: {Energy}");
            }
        }
        public void Rest()
        {

            if (Energy <= 100)
            {
                Energy = Energy + 30;
                Console.WriteLine($"{Name} отдыхает, энергия: {Energy}");
            }

        }
    }
}
