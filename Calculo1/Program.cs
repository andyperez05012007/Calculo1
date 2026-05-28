using System;

class Program
{
    static void Main()
    {
        Console.Title = "Menú Derivadas en C#";
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool salir = false;

        while (!salir)
        {

            Console.Clear();
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("========================================");
            Console.WriteLine("         🌟 MENÚ PRINCIPAL 🌟           ");
            Console.WriteLine("========================================");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("1. f(x) = ax + b");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("2. f(x) = ax^2 + bx + c");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("3. f(x) = ax^3 + bx^2 + cx + d");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("4. Salir");
            Console.ResetColor();

            Console.Write("\nSeleccione una opción (1-4): ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    MostrarMensaje("Has elegido f(x) = ax + b", ConsoleColor.Yellow);
                    DerivadaFuncion1();
                    break;
                case "2":
                    MostrarMensaje("Has elegido f(x) = ax^2 + bx + c", ConsoleColor.Cyan);
                    DerivadaFuncion2();
                    break;
                case "3":
                    MostrarMensaje("Has elegido f(x) = ax^3 + bx^2 + cx + d", ConsoleColor.Green);
                    DerivadaFuncion3();
                    break;
                case "4":
                    MostrarMensaje("Saliendo del programa...", ConsoleColor.Red);
                    salir = true;
                    break;
                default:
                    MostrarMensaje("Opción inválida. Intente de nuevo.", ConsoleColor.Magenta);
                    break;
            }

            if (!salir)
            {
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }


    static void MostrarMensaje(string mensaje, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine("\n" + mensaje);
        Console.ResetColor();
    }


    static void DerivadaFuncion1()
    {
        Console.WriteLine("Ingrese el coeficiente a:");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el exponente n:");
        double n = Convert.ToDouble(Console.ReadLine());


        Console.WriteLine("Ingrese la constante b:");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine($"La función es: f(x) = {FormatoTermino(a, n)} {FormatoConstante(b)}");


        double coef = a * n;
        double exp = n - 1;

        Console.WriteLine($"La derivada es: f'x = {FormatoTermino(coef, exp)}");
    }


    static void DerivadaFuncion2()
    {
        Console.WriteLine("Ingrese el coeficiente a:");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el exponente n:");
        double n = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el coeficiente b:");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el exponente m:");
        double m = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese la constante c:");
        double c = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine($"La función es: f(x) = {FormatoTermino(a, n)} {FormatoTermino(b, m)} {FormatoConstante(c)}");

        double coef1 = a * n;
        double exp1 = n - 1;

        double coef2 = b * m;
        double exp2 = m - 1;

        Console.WriteLine($"La derivada es: f'x = {FormatoTermino(coef1, exp1)} {FormatoTermino(coef2, exp2)}");
    }

    static void DerivadaFuncion3()
    {
        Console.WriteLine("Ingrese el coeficiente a:");
        double a = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el exponente n:");
        double n = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el coeficiente b:");
        double b = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el exponente m:");
        double m = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el coeficiente c:");
        double d = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el exponente p:");
        double p = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese la constante d:");
        double c = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine($"La función es: f(x) = {FormatoTermino(a, n)} {FormatoTermino(b, m)} {FormatoTermino(d, p)} {FormatoConstante(c)}");
        double coef1 = a * n;
        double exp1 = n - 1;
        double coef2 = b * m;
        double exp2 = m - 1;
        double coef3 = d * p;
        double exp3 = p - 1;
        Console.WriteLine($"La derivada es: f'x = {FormatoTermino(coef1, exp1)} {FormatoTermino(coef2, exp2)} {FormatoTermino(coef3, exp3)}");
    }
    static string FormatoTermino(double coef, double exp)
    {
        if (coef == 0) return "";
        string signo = coef > 0 ? "+" : "-";
        return $"{signo}{Math.Abs(coef)}x^{exp}";
    }

    static string FormatoConstante(double c)
    {
        if (c == 0) return "";
        string signo = c > 0 ? "+" : "-";
        return $"{signo}{Math.Abs(c)}";
    }
}
