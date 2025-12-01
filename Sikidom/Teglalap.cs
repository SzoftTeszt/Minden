using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sikidom
{
    public class Teglalap
    {
        public int a;
        public int b;

        public Teglalap()
        {
        }

        public Teglalap(int a, int b)
        {
            this.a = a;
            this.b = b;
        }

        public int Kerulet()
        {
            return 2 * (a + b);
        }

        public int Terulet()
        {
            return a * b;
        }

        public override string? ToString()
        {
            //return "Én egy téglalap vagyok, oldalaim "+a+" és "+b+" cm!";
            return $"Én egy téglalap vagyok, oldalaim {a} és {b} cm!";
        }
    }
}
