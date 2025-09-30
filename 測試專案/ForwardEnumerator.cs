using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 測試專案
{
    internal class ForwardEnumerator : IEnumerator
    {
        private int index = -1;
        Students students;
        public object Current => students[index];

        public ForwardEnumerator(Students students)
        {

            this.students = students;
        }

        public bool MoveNext()
        {
            index++;
            return index < this.students.Count;
        }

        public void Reset()
        {
            index = -1;
        }
    }
}
