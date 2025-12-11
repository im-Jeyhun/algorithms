using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algos
{
    public class Concurrency
    {
        public void R()
        {
            Task.Run(() => { }).Wait();
            Thread thread = new Thread(() => { Console.WriteLine("s"); });

            thread.Start();
        }
    }
}
