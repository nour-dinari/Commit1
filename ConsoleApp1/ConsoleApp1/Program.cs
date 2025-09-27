using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Point p = new Point();
            p.X = 2;
            p.Y = 3;
            Console.Write("p : "); ; p.Afficher();

            Point q = new Point();
            q.Copycoord(p);
            q.X++;
            Console.Write("\np : "); p.Afficher();
            Console.Write("q : "); q.Afficher();

            
            Point r = p.Copypoint();
            r.Y++;
            Console.Write("\np: "); p.Afficher();
            Console.Write("r: "); r.Afficher();

            Point s = p; // meme objet a deux references differentes 
            s.Y = 10;
            Console.Write("\np: "); p.Afficher();
            Console.Write("s: "); s.Afficher();

            Point_3D p3 = new Point_3D();
            
                p3.X = 2;
                p3.Y = 3;
                p3.Z = 4;

            Console.Write("\np : ");
            Console.Write("p3 : "); ; p3.Afficher();

            Console.ReadKey();
        }
    }
}
