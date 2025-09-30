using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 測試專案
{
    internal class Students : IEnumerable
    {
        public String Name1 { get; set; }
        public String Name2 { get; set; }
        public String Name3 { get; set; }
        public String Name4 { get; set; }
        public String Name5 { get; set; }

        public int Count = 5;

        public Students()
        {
        }
        public String this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0:
                        return Name1;
                    case 1:
                        return Name2;
                    case 2:
                        return Name3;
                    case 3:
                        return Name4;
                    case 4:
                        return Name5;
                }
                throw new IndexOutOfRangeException();
            }

            set
            {
                switch (index)
                {
                    case 0:
                        Name1 = value;
                        break;
                    case 1:
                        Name2 = value;
                        break;
                    case 2:
                        Name3 = value;
                        break;
                    case 3:
                        Name4 = value;
                        break;
                    case 4:
                        Name5 = value;
                        break;
                }
            }
        }

        public IEnumerator GetEnumerator()
        {
            return new ForwardEnumerator(this);
        }

        public void Add(String name)
        {

        }
    }
}
