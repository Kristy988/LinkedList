using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KristyList<int> list = new KristyList<int>();

            Node<int> nodeA = new Node<int>(1);
            Node<int> nodeB = new Node<int>(2);
            Node<int> nodeC = new Node<int>(3);
            Node<int> nodeD = new Node<int>(4);
            Node<int> nodeE = new Node<int>(5);

            list.head = nodeA;
            nodeA.Next = nodeB;
            nodeB.Next = nodeC;
            nodeC.Next = nodeD;
            nodeD.Next = nodeE;

            list.Count += 5;

            KristyList<string> list2 = new KristyList<string>();

            Node<string> nodeG = new Node<string>("G");
            Node<string> nodeH = new Node<string>("H");
            Node<string> nodeI = new Node<string>("I");

            list2.head = nodeG;
            nodeG.Next = nodeH;
            nodeH.Next = nodeI;
            //nodeI.Next = nodeC;
            list2.Count = 3;

            //list.AddRange(list2);
            // == 要換成 .Equals
            KristyList<int> list3 = new KristyList<int>();
            list3 = list.Select<int>(x => x % 2);
            foreach (int x in list3)
            {
                Console.WriteLine(x);
            }
            //Node nextNode = list.head;
            //while (nextNode.Next != null)
            //{
            //    Console.WriteLine(nextNode.Data);
            //    nextNode = nextNode.Next;
            //}
            //for (int i = 0; i < list.Count; i++)
            //{
            //    Console.WriteLine(list[i]);
            //}
            //foreach (var node in list)
            //{
            //    Console.WriteLine(node);
            //}



            //list.Add("A");
            //list.Add("B");
            //list.Add("C");
            //list.Add("D");
            //list.Add("E");


            ////list.Remove("C");
            ////list.Insert(7, "F");



            //KristyList list2 = new KristyList();
            //list2.Add("G");
            //list2.Add("H");
            //list2.Add("I");

            ////加list進list
            //list.AddRange(list2);


            //KristyList list3 = new KristyList();
            //list3.Add("D");
            //list3.Add("I");
            //list3.Add("G");

            //list.RemoveRange(list3); // 先能夠做到連續刪除，再來才是思考 如果不是連續資料的話 那怎麼處理 ex:ACG

            //for (int i = 0; i < list.Count; i++)
            //{
            //    Console.WriteLine(list[i]);
            //}



            Console.ReadKey();
        }
    }
}
