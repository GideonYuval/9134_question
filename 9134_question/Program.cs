using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9134
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Node<int> l;

            // true cases
            l = Arr2Node(new int[] { 1, 3, 8, 6, 2 });
            Console.WriteLine(IsBitonic(l)); // T

            l = Arr2Node(new int[] { 1, 3, 2 });
            Console.WriteLine(IsBitonic(l)); // T (minimal)

            l = Arr2Node(new int[] { 2, 5, 9, 4, 1, -3 });
            Console.WriteLine(IsBitonic(l)); // T

            // false cases - only up
            l = Arr2Node(new int[] { 1, 2, 3, 4 });
            Console.WriteLine(IsBitonic(l)); // F

            // false cases - only down
            l = Arr2Node(new int[] { 4, 3, 2 });
            Console.WriteLine(IsBitonic(l)); // F   

            // false cases - down then up
            l = Arr2Node(new int[] { 1, 3, 2, 4 });
            Console.WriteLine(IsBitonic(l)); // F

            // false cases - not strict (plateau)
            l = Arr2Node(new int[] { 1, 3, 3, 2 });
            Console.WriteLine(IsBitonic(l)); // F

            // false cases - multiple turns
            l = Arr2Node(new int[] { 1, 4, 2, 3, 1 });
            Console.WriteLine(IsBitonic(l)); // F

            l = Arr2Node(new int[] { 1, 5, 3, 4, 2 });
            Console.WriteLine(IsBitonic(l)); // F

            // special cases
            l = null;
            Console.WriteLine(IsBitonic(l)); // F

            l = Arr2Node(new int[] { 7 });
            Console.WriteLine(IsBitonic(l)); // F

            l = Arr2Node(new int[] { 1, 2 });
            Console.WriteLine(IsBitonic(l)); // F

            l = Arr2Node(new int[] { 2, 1 });
            Console.WriteLine(IsBitonic(l)); // F
        }


        static Node<int> Arr2Node(int[] arr)
        {
            Node<int> first = new Node<int>(arr[0]);
            Node<int> curr = first;
            for (int i = 1; i < arr.Length; i++)
            {
                curr.SetNext(new Node<int>(arr[i]));
                curr = curr.GetNext();
            }
            return first;
        }

        // return true if the list strictly increases and then strictly decreases
        // (exactly one turning point: up then down)
        // return false otherwise
        //
        // examples:
        // l: ->1->3->8->6->2 returns true  (up then down)
        // l: ->1->3->2 returns true        (minimal up then down)
        //
        // l: ->1->2->3->4 returns false    (only up)
        // l: ->4->3->2 returns false       (only down)
        // l: ->1->3->2->4 returns false    (down then up)
        // l: ->1->3->3->2 returns false    (not strict)
        //
        // special cases:
        // l: null returns false
        // l: ->7 returns false
        // l: ->1->2 returns false
        // l: ->2->1 returns false

        static bool IsBitonic(Node<int> n)
        {
            return true;
        }


    }
}
