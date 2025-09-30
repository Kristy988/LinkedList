using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedList
{
    internal class Backward<T> : System.Collections.IEnumerator
    {
        private int index = 0;
        KristyList<T> kristyList = null;
        public Backward(KristyList<T> kristyList)
        {
            this.kristyList = kristyList;
            index = kristyList.Count;
        }
        public object Current
        {
            get { return kristyList[index]; }
        }
        public bool MoveNext()
        {
            index--;
            return index < 0 ? false : true;
        }

        public void Reset()
        {
            index = kristyList.Count;
        }
    }
}
