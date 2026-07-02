using System;
using System.Collections.Generic;
using System.Text;

namespace Arbol
{
    internal class ChildNode
    {
        public BTreeNode Node;
        public ChildNode Next;
        public ChildNode(BTreeNode node) { Node = node; }
    }
}
