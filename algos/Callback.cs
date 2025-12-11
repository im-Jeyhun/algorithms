using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algos
{
    public class Callback
    {
        public delegate void Notify(string message);


        public void ProcessData(int data, Notify callback)
        {
            //is gedir
            string result = $"Data {data} processed.";


            callback(result);
        }

        public void ProcessData2(int data, Action<string> callback)
        {
            //is gedir
            string result = $"Data {data} processed.";

            callback(result);

        }

        public class CallbackExample
        {
            public void Show()
            {
                Callback callback = new Callback();

                string te = "0";

                callback.ProcessData(100, x => Console.WriteLine(x + 10));

                callback.ProcessData(200, x => { te = x; });

                callback.ProcessData2(300, x => Console.WriteLine(x + 20));

            }

        }
    }
}
