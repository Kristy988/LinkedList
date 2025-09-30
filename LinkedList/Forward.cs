using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedList
{
    internal class Forward<T> : System.Collections.IEnumerator
    {
        private int index = -1;
        KristyList<T> kristyList = null;
        public Forward(KristyList<T> kristyList)
        {
            this.kristyList = kristyList;
        }
        public object Current
        {
            get { return kristyList[index]; }
        }
        public bool MoveNext()
        {
            index++;
            return index >= kristyList.Count ? false : true;
        }

        public void Reset()
        {
            index = -1;
        }
    }
}
