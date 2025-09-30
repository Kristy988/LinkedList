using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedList
{
    internal static class Extension
    {
        public static KristyList<T> Where<T>(this IEnumerable datas, Func<T, bool> condition)
        {
            KristyList<T> Result = new KristyList<T>();
            foreach (T data in datas)
            {
                if (condition(data))
                {
                    Result.Add(data);
                }
            }
            return Result;
        }
        public static KristyList<T> Select<T>(this IEnumerable datas, Func<T, T> condition)
        {
            KristyList<T> Result = new KristyList<T>();

            foreach (T data in datas)
            {
                Result.Add(condition.Invoke(data));
            }
            return Result;
        }
    }
}
