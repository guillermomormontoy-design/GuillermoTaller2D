using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClaseSemana3
{
    internal class Menu
    {
        public void Execute()
        {
            /*float b;
            float h;
            Console.WriteLine("Introduce la base");
            b = float.Parse(Console.ReadLine());
            Console.WriteLine("Introduce la altura");
            h = float.Parse(Console.ReadLine());
            Triangle t = new Triangle(b, h);
            Console.WriteLine($"El area es{t.CalculateArea()}");*/

            /*float b;
            float h;
            Console.WriteLine("Introduce la base");
            b = float.Parse(Console.ReadLine());
            Console.WriteLine("Introduce la altura");
            h = float.Parse(Console.ReadLine());
            Rectangulo t = new Rectangulo(b, h);
            Console.WriteLine($"El area es{t.CalculateArea()}");*/

            /*float b;
            float h;
            Console.WriteLine("Introduce la base");
            b = float.Parse(Console.ReadLine());
            Console.WriteLine("Introduce la altura");
            h = float.Parse(Console.ReadLine());
            Rectangulo t = new Rectangulo(b, h);
            Console.WriteLine($"El area es{t.CalculateArea()}");*/

            /*float d;
            Console.WriteLine("Introduce el diametro");
            d = float.Parse(Console.ReadLine());
            Circulo t = new Circulo(d, 2);
            Console.WriteLine($"El radio es{t.CalculateRadio()}");*/

            /*float p;
            float r;
            Console.WriteLine("Introduce pi");
            p = float.Parse(Console.ReadLine());
            Console.WriteLine("Introduce el radio");
            r = float.Parse(Console.ReadLine());
            Circulo t = new Circulo(3.14f, r);
            Console.WriteLine($"El area es{t.CalculateArea()}");*/

            Console.WriteLine("Que figura quieres operar: Triangulo, rectangulo, circulo");
            string Rectangulo = Console.ReadLine();

            float b;
            float h;
            float bas;
            float altura;
            float C;

            Console.WriteLine("Introduce la base");
            bas = float.Parse(Console.ReadLine());
            Console.WriteLine("Introduce la altura");
            altura = float.Parse(Console.ReadLine());
            Rectangulo t = new Rectangulo(bas, altura);
            Console.WriteLine($"El area es{t.CalculateArea()}");
        }
    }
}
