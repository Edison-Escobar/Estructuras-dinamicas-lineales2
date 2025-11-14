using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Estructuras_dinámicas_lineales.Clases
{
    public class PlayList
    {
        private Node Head;
        private Node Current;

        public void AddList(Song s)
        {
            Node newNode = new Node(s);
            if (Head == null)
            {
                Head = newNode;
                Head.Next = Head;
                Head.Prev = Head;
                Current = Head;
                return;
            }

            Node tail = Head.Prev;
            tail.Next = newNode;

            newNode.Next = Head;
            Head.Prev = newNode;
        }

        public void RemoveById(Guid id)
        {
            if (Head == null) return;

            Node temp = Head;

            do
            {
                if (temp.Data.Id == id)
                {
                    if (temp == Head && Head.Next == Head)
                    {
                        Head = null;
                        Current = null;
                        return;
                    }

                    temp.Prev.Next = temp.Next;
                    temp.Next.Prev = temp.Prev;

                    if (temp == Head)
                        Head = temp.Next;

                    if (temp == Current)
                        Current = temp.Next;

                    return;

                }
                temp = temp.Next;
            } while (temp != Head);


        }

        public Song Next()
        {
            if (Current == null) return null;

            Current = Current.Next;
            return Current.Data;
        }

        public Song Prev()
        {
            if (Current == null)

            Current = Current.Prev;
            return Current.Data;
        }

        public void Shuffle (int seed)
        {
            if (Head == null) return;

            List<Node> nodes = new List<Node>();
            Node temp = Head;

            do
            {
                nodes.Add(temp);
                temp = temp.Next;
            } while (temp != Head);

            Random rng = new Random(seed);


            for (int i = nodes.Count -1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (nodes[i], nodes[j]) = (nodes[j], nodes[i]);
            }

            for (int i = 0; i < nodes.Count; i++)
            {
                nodes[i].Next = nodes[(i + 1) % nodes.Count];
                nodes[i].Prev = nodes[(i - 1 + nodes.Count) % nodes.Count];
            }

            Head = nodes[0];
            Current = Head;
        }

        public string ExportJson()
        {
            List<string> titles = new List<string>();
            if (Head == null) return "[]";

            Node temp = Head;

            do
            {
                titles.Add(temp.Data.Title);
                temp = temp.Next;
            } while (temp != Head);

            return JsonSerializer.Serialize(titles);
        }
    }
}

