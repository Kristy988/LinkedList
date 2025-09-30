using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yield_Return_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var mailList = GetData2();

            mailList.GetEnumerator();

            //foreach (var mail in mailList)
            //{
            //    Console.WriteLine($"Recieved : {mail.Title}");
            //}

            Dictionary<string, string> result;

            Console.ReadKey();
        }

        static List<Mail> GetData()
        {
            var mailList = new List<Mail>();
            int buffer_size = 1024 * 1024 * 4;
            Random rnd = new Random();
            for (int index = 0; index < 1024; index++)
            {
                var _buffer = new byte[buffer_size];
                rnd.NextBytes(_buffer);

                mailList.Add(new Mail()
                {
                    Title = $"buffer[{index}],{buffer_size / 1024 / 1024}MB",
                    Buffer = _buffer,
                });
                Task.Delay(50).Wait();
            }
            return mailList;
        }
        static IEnumerable<Mail> GetData2()
        {
            Console.WriteLine("Hello");
            int buffer_size = 1024 * 1024 * 4;
            Random rnd = new Random();
            for (int index = 0; index < 1024; index++)
            {
                var _buffer = new byte[buffer_size];
                rnd.NextBytes(_buffer);

                yield return new Mail()
                {

                    Title = $"buffer[{index}],{buffer_size / 1024 / 1024}MB",
                    Buffer = _buffer,
                };
                Task.Delay(50).Wait();
            }
            yield break;
        }
    }
}
