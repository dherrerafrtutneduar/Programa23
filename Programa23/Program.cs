namespace Programa23;

class Program
{
            static void Main(string[] args)
        {
            Console.WriteLine("--- 3. OPERADORES DE COMPARACIÓN ---");

            int miEdad = 25;
            int edadMinima = 18;

            Console.WriteLine("¿Es mi edad igual a 18?: " + (miEdad == 18));
            Console.WriteLine("¿Es mi edad diferente de 18?: " + (miEdad != 18));
            Console.WriteLine("¿Soy mayor que la mínima?: " + (miEdad > edadMinima));
            Console.WriteLine("¿Soy menor o igual a 25?: " + (miEdad <= 25));

            Console.ReadLine();
        }
}
