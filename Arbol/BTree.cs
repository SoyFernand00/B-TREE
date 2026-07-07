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

        public bool Buscar(int key) => Buscar(root, key);

        private bool Buscar(BTreeNode node, int key)
        {
            KeyNode k = node.KeysHead;
            while (k != null && key > k.Key) k = k.Next;
            if (k != null && k.Key == key) return true;
            if (node.IsLeaf) return false;

            ChildNode c = node.ChildrenHead;
            KeyNode tempK = node.KeysHead;
            while (tempK != null && key > tempK.Key) { c = c.Next; tempK = tempK.Next; }
            return Buscar(c.Node, key);
        }

        public void Eliminar(int key)
        {
            if (root == null) return;
            Eliminar(root, key);
            if (root.KeysHead == null && !root.IsLeaf) root = root.ChildrenHead.Node;
        }

        private void Eliminar(BTreeNode node, int key)
        {
            int idx = 0;
            KeyNode k = node.KeysHead;
            while (k != null && k.Key < key) { k = k.Next; idx++; }

            if (k != null && k.Key == key)
            {
                if (node.IsLeaf)
                {
                    if (idx == 0) node.KeysHead = node.KeysHead.Next;
                    else
                    {
                        KeyNode prev = node.KeysHead;
                        for (int i = 0; i < idx - 1; i++) prev = prev.Next;
                        prev.Next = prev.Next.Next;
                    }
                }
            }
            else if (!node.IsLeaf)
            {
                ChildNode c = node.ChildrenHead;
                for (int i = 0; i < idx; i++) c = c.Next;
                Eliminar(c.Node, key);
            }
        }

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
            else InsertarNoLleno(root, key);
        }

        private void SplitChild(BTreeNode padre, int index, BTreeNode nodoLleno)
        {
            BTreeNode nuevoNodo = new BTreeNode();
            KeyNode temp = nodoLleno.KeysHead;
            for (int i = 0; i < t - 2; i++) temp = temp.Next;
            KeyNode claveMedia = temp.Next;
            nuevoNodo.KeysHead = claveMedia.Next;
            temp.Next = null;
            if (!nodoLleno.IsLeaf)
            {
                ChildNode tempChild = nodoLleno.ChildrenHead;
                for (int i = 0; i < t - 1; i++) tempChild = tempChild.Next;
                nuevoNodo.ChildrenHead = tempChild.Next;
                tempChild.Next = null;
            }
            padre.InsertKey(claveMedia.Key);
            ChildNode nuevoHijo = new ChildNode(nuevoNodo);
            ChildNode current = padre.ChildrenHead;
            if (current.Node == nodoLleno) { nuevoHijo.Next = current.Next; current.Next = nuevoHijo; }
            else
            {
                while (current.Next != null && current.Next.Node != nodoLleno) current = current.Next;
                nuevoHijo.Next = current.Next.Next;
                current.Next.Next = nuevoHijo;
            }
        }

        private void InsertarNoLleno(BTreeNode nodo, int key)
        {
            if (nodo.IsLeaf) nodo.InsertKey(key);
            else
            {
                ChildNode hijoDondeBajar = EncontrarHijoCorrecto(nodo, key);
                if (hijoDondeBajar.Node.GetKeyCount() == (2 * t - 1))
                {
                    SplitChild(nodo, 0, hijoDondeBajar.Node);
                    hijoDondeBajar = EncontrarHijoCorrecto(nodo, key);
                }
                InsertarNoLleno(hijoDondeBajar.Node, key);
            }
        }

        private ChildNode EncontrarHijoCorrecto(BTreeNode nodo, int key)
        {
            KeyNode k = nodo.KeysHead;
            ChildNode c = nodo.ChildrenHead;
            while (k != null && key > k.Key) { k = k.Next; c = c.Next; }
            return c;
        }

        public void ImprimirArbol(BTreeNode nodo, int nivel = 0)
        {
            if (nodo == null) return;
            string indent = new string(' ', nivel * 4);
            ChildNode currentChild = nodo.ChildrenHead;
            KeyNode currentKey = nodo.KeysHead;
            while (currentKey != null || currentChild != null)
            {
                if (currentChild != null) { ImprimirArbol(currentChild.Node, nivel + 1); currentChild = currentChild.Next; }
                if (currentKey != null) { Console.WriteLine(indent + "[" + currentKey.Key + "]"); currentKey = currentKey.Next; }
            }
            if (currentChild != null) ImprimirArbol(currentChild.Node, nivel + 1);
        }
    }
}
