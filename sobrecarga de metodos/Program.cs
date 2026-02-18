using System;

namespace sobrecarga_de_metodos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculadora obj = new Calculadora();
            obj.MostrarSuma2();
            obj.MostrarSuma3();
            obj.MostrarSuma4();
        }
    }

    public class Calculadora
    {
        public Calculadora()
        {
        }

        public int Sumar(int x, int y)
        {
            return x + y;
        }

        public int Sumar(int x, int y, int z)
        {
            return x + y + z;
        }

        public int Sumar(int w, int x, int y, int z)
        {
            return w + x + y + z;
        }

        public void MostrarSuma2()
        {
            Console.WriteLine("Suma de 2 números:");
            int a = validar("Ingrese el primer número: ");
            int b = validar("Ingrese el segundo número: ");
            int suma2 = Sumar(a, b);
            Console.WriteLine($"Resultado (2 números): {a} + {b} = {suma2}");
            Console.WriteLine();
        }

        public void MostrarSuma3()
        {
            Console.WriteLine("Suma de 3 números:");
            int a = validar("Ingrese el primer número: ");
            int b = validar("Ingrese el segundo número: ");
            int c = validar("Ingrese el tercer número: ");
            int suma3 = Sumar(a, b, c);
            Console.WriteLine($"Resultado (3 números): {a} + {b} + {c} = {suma3}");
            Console.WriteLine();
        }

        public void MostrarSuma4()
        {
            Console.WriteLine("Suma de 4 números:");
            int a = validar("Ingrese el primer número: ");
            int b = validar("Ingrese el segundo número: ");
            int c = validar("Ingrese el tercer número: ");
            int d = validar("Ingrese el cuarto número: ");
            int suma4 = Sumar(a, b, c, d);
            Console.WriteLine($"Resultado (4 números): {a} + {b} + {c} + {d} = {suma4}");
            Console.WriteLine();
            Console.WriteLine("Presione una tecla para salir...");
            Console.ReadKey();
        }

        public int validar(string n)
        {
            Console.Write(n);
            return Convert.ToInt32(Console.ReadLine());
        }
    }
}
