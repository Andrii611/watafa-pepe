namespace Ruutvõrrand
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ruutvõrrand (ax² + bx + c = 0)");

            //ax2 + bx + c 
            
            //kasutaja peab saama sisestada väärtuseid a, b ja c


            Console.Write("Sisesta a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Sisesta b: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Sisesta c: ");
            double c = double.Parse(Console.ReadLine());

            if (a == 0)
            {
                Console.WriteLine("See ei ole ruutvõrrand (a ei tohi olla 0).");
                return;
            }

            double d = b * b - 4 * a * c;

            if (d > 0)
            {
                double x1 = (-b + Math.Sqrt(d)) / (2 * a);
                double x2 = (-b - Math.Sqrt(d)) / (2 * a);
                Console.WriteLine($"Võrrandil on kaks lahendit: x₁ = {x1}, x₂ = {x2}");
            }
            else if (d == 0)
            {
                double x = -b / (2 * a);
                Console.WriteLine($"Võrrandil on üks lahend: x = {x}");
            }
            else
            {
                Console.WriteLine("Võrrandil ei ole reaalarvulisi lahendeid.");
            }
        }
    }
}
