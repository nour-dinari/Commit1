using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Point_3D : Point
    {
        public int Z { get; set; }

        public Point_3D()
        { }
        public Point_3D(int a, int b, int c) : base(a, b)
        {
            //this.X = a;
            //this.Y = b;
            this.Z = c;
        }
        public new void Afficher()
        { Console.WriteLine(" x={0}, y={1}, z={2}", X, Y, Z); }
        public void Deplacer(int a, int b, int c)
        {
            base.Deplacer(a, b);
            Z += c;

        }
        public void Copycoord(Point_3D autre)
        {
            base.Copycoord(autre);

            this.Z = autre.Z;

        }
        public new Point_3D Copypoint()
        {
            Point_3D pt = new Point_3D();
            pt.Copycoord(this);
            return pt;
        }


    }
}
