using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estructuras_dinámicas_lineales.Clases
{
    public class Node
    {
        public Song Data { get; set; }
        public Node Next { get; set; }
        public Node Prev { get; set; }


        public Node(Song data)
        {
            Data = data;
        }
    }
}
