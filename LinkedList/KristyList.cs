using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LinkedList
{
    internal class KristyList<T> : IEnumerable
    {
        public Node<T> head = null;
        public int Count = 0;
        private int index = -1;
        public T this[int index]
        {
            get
            {

                if (index == 0)
                {
                    return head.Data;
                }
                if (index < 0)
                {
                    throw new IndexOutOfRangeException();
                }

                Node<T> node = FindNodeByIndex(index);
                return node.Data;
            }
            set
            {
                Insert(index, value);
            }
        }

        private bool Detect()
        {
            Node<T> slowNode = head;
            Node<T> fastNode = head.Next;
            while (fastNode.Next != null)
            {
                if (!slowNode.Data.Equals(fastNode.Data))
                {
                    slowNode = slowNode.Next;
                    fastNode = fastNode.Next.Next;
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        public void Add(T data)
        {
            Node<T> node = new Node<T>(data);
            Count++;

            if (head == null)
            {
                head = node;
                return;
            }

            Node<T> nextNode = head;
            while (nextNode.Next != null)
            {
                nextNode = nextNode.Next;
            }
            nextNode.Next = node;

        }
        public void Remove(T data)
        {

            Count--;
            if (head.Data.Equals(data))
            {
                head = head.Next;
                return;
            }
            Node<T> nextNode = null;
            Node<T> preNode = head;


            while (preNode.Next != null)
            {

                if (preNode.Next.Data.Equals(data))
                {
                    nextNode = preNode.Next.Next;
                    preNode.Next = nextNode;
                }

                else
                    preNode = preNode.Next;
            }
        }

        public void Insert(int index, T data)
        {
            Node<T> node = new Node<T>(data);

            if (index == 0)
            {
                node.Next = head;
                head = node;
                Count++;
                return;
            }
            if (index < 0)
            {
                throw new IndexOutOfRangeException();
            }

            Node<T> preNode = FindNodeByIndex(index - 1);
            Node<T> nextnode = preNode.Next;
            node.Next = nextnode;
            preNode.Next = node;
            Count++;
        }
        public void AddRange(KristyList<T> list)
        {
            Node<T> nextNode = head;
            while (nextNode.Next != null)
            {
                nextNode = nextNode.Next;
            }
            nextNode.Next = list.head;
            bool loopCheck = Detect();
            if (loopCheck)
            {
                nextNode.Next = null;
                return;
            }
            Count = Count + list.Count;
        }
        public void RemoveRange(KristyList<T> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Remove(list[i]);
            }

        }



        private Node<T> FindNodeByIndex(int index)
        {
            Node<T> node = head;
            index = index < Count ? index : Count;
            for (int i = 0; i < index; i++)
            {
                node = node.Next;
            }
            return node;
        }

        public IEnumerator GetEnumerator()
        {
            IEnumerator backward = new Backward<T>(this);
            return backward;
        }


    }
}

