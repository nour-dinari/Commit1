using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Point()
        { }
        public Point(int a)
        { this.X = a; }
        public Point(int a, int b)
        {
            this.X = a;
            this.Y = b;
        }
        public void Afficher()
        { Console.WriteLine(" x={0}, y={1}", X, Y); }
        public void Copycoord(Point autre)
        { this.X = autre.X;
            this.X = autre.Y;
        }
        public void Deplacer(int a, int b)
        { X += a;
          Y = Y + b;
        }
        public Point Copypoint()
        { Point pt = new Point();
            pt.Copycoord(this);
            return pt;
        }

    }





}
