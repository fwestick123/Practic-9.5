using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pet Druzhok = new Pet("Дружок", 100);
            Druzhok.Play();
            Druzhok.Play();
            Druzhok.Play();
            Druzhok.Play();
            Druzhok.Rest();
            Druzhok.Rest();
            Druzhok.Rest();
        }
    }
}
