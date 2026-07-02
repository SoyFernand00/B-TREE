using Arbol;
internal class Program
{
    public static BTree miArbol = new BTree(2); // Grado 2

    static void Main(string[] args)
    {
        int op;
        do
        {
            Console.WriteLine("\n--- Menú B-Tree (Grupo 5) ---");
            Console.WriteLine("1. Insertar edad");
            Console.WriteLine("2. Mostrar Árbol");
            Console.WriteLine("3. Salir");
            Console.Write("Opción: ");
            op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                Console.Write("Edad: ");
                miArbol.Insertar(int.Parse(Console.ReadLine()));
                break;
                case 2:
                    if (miArbol.root != null)
                        miArbol.ImprimirArbol(miArbol.root);
                    else
                        Console.WriteLine("El árbol está vacío.");
                    break;
            }
        } while (op != 3);
    }
}