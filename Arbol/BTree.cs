using System;
using System.Collections.Generic;
using System.Text;

namespace Arbol
{
    internal class BTree
    {
        public BTreeNode root;
        private int t;

        public BTree(int gradoMinimo) { this.t = gradoMinimo; root = new BTreeNode(); }

        // --- EL MOTOR: Insertar ---
        public void Insertar(int key)
        {
            if (root.GetKeyCount() == (2 * t - 1))
            {
                BTreeNode nuevaRaiz = new BTreeNode();
                nuevaRaiz.ChildrenHead = new ChildNode(root);
                SplitChild(nuevaRaiz, 0, root);
                InsertarNoLleno(nuevaRaiz, key);
                root = nuevaRaiz;
            }
            else { InsertarNoLleno(root, key); }
        }

        // --- LA DIVISIÓN ---
        private void SplitChild(BTreeNode padre, int index, BTreeNode nodoLleno)
        {
            BTreeNode nuevoNodo = new BTreeNode();
            nuevoNodo.ChildrenHead = null; // Asumimos que es hoja temporalmente

            // 1. Extraer la mediana
            KeyNode temp = nodoLleno.KeysHead;
            // Debemos posicionarnos en la posición (t-1)
            for (int i = 0; i < t - 2; i++) temp = temp.Next;
            KeyNode claveMedia = temp.Next;

            // 2. Mover claves al nuevoNodo
            nuevoNodo.KeysHead = claveMedia.Next;
            temp.Next = null; // Rompemos el enlace del nodo lleno original

            // 3. Mover hijos si no es hoja
            if (!nodoLleno.IsLeaf)
            {
                ChildNode tempChild = nodoLleno.ChildrenHead;
                for (int i = 0; i < t - 1; i++) tempChild = tempChild.Next;
                nuevoNodo.ChildrenHead = tempChild.Next;
                tempChild.Next = null;
            }

            // 4. Insertar la clave media en el padre
            padre.InsertKey(claveMedia.Key);

            // 5. Ajustar el puntero del hijo en el padre
            ChildNode nuevoHijo = new ChildNode(nuevoNodo);

            // Buscamos la posición correcta en ChildrenHead del padre
            // para insertar el nuevoNodo justo después de nodoLleno
            ChildNode current = padre.ChildrenHead;
            if (current.Node == nodoLleno)
            {
                nuevoHijo.Next = current.Next;
                current.Next = nuevoHijo;
            }
            else
            {
                while (current.Next != null && current.Next.Node != nodoLleno)
                    current = current.Next;
                nuevoHijo.Next = current.Next.Next;
                current.Next.Next = nuevoHijo;
            }
        }

        // --- LA BÚSQUEDA DEL CAMINO ---
        private void InsertarNoLleno(BTreeNode nodo, int key)
        {
            if (nodo.IsLeaf)
            {
                nodo.InsertKey(key);
            }
            else
            {
                // 1. Buscar el hijo por el cual debemos bajar
                ChildNode hijoDondeBajar = EncontrarHijoCorrecto(nodo, key);

                // 2. Si el hijo está lleno, lo dividimos primero
                if (hijoDondeBajar.Node.GetKeyCount() == (2 * t - 1))
                {
                    // Realizamos el Split
                    SplitChild(nodo, 0, hijoDondeBajar.Node);
                    // Después del Split, la clave media subió al nodo actual.
                    // Debemos verificar si nuestra 'key' es mayor que esa nueva clave
                    // para saber si debemos bajar por el hijo original o por el nuevo hermano.

                    // Reevaluamos el hijo correcto tras la partición
                    hijoDondeBajar = EncontrarHijoCorrecto(nodo, key);
                }

                // 3. Bajamos recursivamente al hijo adecuado
                InsertarNoLleno(hijoDondeBajar.Node, key);
            }
        }
        private ChildNode EncontrarHijoCorrecto(BTreeNode nodo, int key)
        {
            KeyNode k = nodo.KeysHead;
            ChildNode c = nodo.ChildrenHead;

            // Mientras haya claves y la clave sea menor o igual al valor
            while (k != null && key > k.Key)
            {
                k = k.Next;
                c = c.Next;
            }
            // Si c es null, significa que debemos ir por el último hijo (el de la derecha extrema)
            return c;
        }
        public void ImprimirArbol(BTreeNode nodo, int nivel = 0)
        {
            if (nodo == null) return;

            // 1. Imprimir la sangría del nivel
            string indent = new string(' ', nivel * 4);

            // 2. Imprimir los hijos y claves de forma intercalada
            ChildNode currentChild = nodo.ChildrenHead;
            KeyNode currentKey = nodo.KeysHead;

            while (currentKey != null || currentChild != null)
            {
                // Si hay un hijo antes de la clave, lo imprimimos primero (es el sub-árbol izquierdo)
                if (currentChild != null)
                {
                    ImprimirArbol(currentChild.Node, nivel + 1);
                    currentChild = currentChild.Next;
                }

                // Luego imprimimos la clave
                if (currentKey != null)
                {
                    Console.WriteLine(indent + "[" + currentKey.Key + "]");
                    currentKey = currentKey.Next;
                }
            }

            // 3. Imprimir el último hijo (el de la derecha extrema) si existe
            if (currentChild != null)
            {
                ImprimirArbol(currentChild.Node, nivel + 1);
            }
        }
    }
}
