using Arbol;
internal class Program
{
    public static Arbol.BTree miArbol = new Arbol.BTree(2);
    static void Main(string[] args)
    {
        int op;
        do
        {
            Console.WriteLine("\n--- Menú B-Tree ---");
            Console.WriteLine("1. Insertar | 2. Buscar | 3. Eliminar | 4. Mostrar | 5. Salir");
            op = int.Parse(Console.ReadLine());
            switch (op)
            {
                case 1: Console.Write("Valor: "); miArbol.Insertar(int.Parse(Console.ReadLine())); break;
                case 2: Console.Write("Buscar: "); Console.WriteLine(miArbol.Buscar(int.Parse(Console.ReadLine())) ? "Encontrado" : "No encontrado"); break;
                case 3: Console.Write("Eliminar: "); miArbol.Eliminar(int.Parse(Console.ReadLine())); break;
                case 4: miArbol.ImprimirArbol(miArbol.root); break;
            }
        } while (op != 5);
    }
}