using System;
using System.Collections.Generic;
using System.Text;

namespace Arbol
{
    internal class BTreeNode
    {
        public KeyNode KeysHead;
        public ChildNode ChildrenHead;
        public bool IsLeaf => ChildrenHead == null;

        // --- NUEVO MÉTODO ---
        public int GetKeyCount()
        {
            int count = 0;
            KeyNode current = KeysHead;
            while (current != null) { count++; current = current.Next; }
            return count;
        }
        public void InsertKey(int key)
        {
            KeyNode newNode = new KeyNode(key);
            if (KeysHead == null || key < KeysHead.Key)
            {
                newNode.Next = KeysHead;
                KeysHead = newNode;
            }
            else
            {
                KeyNode current = KeysHead;
                while (current.Next != null && current.Next.Key < key)
                {
                    current = current.Next;
                }
                newNode.Next = current.Next;
                current.Next = newNode;
            }
        }
    }
}
