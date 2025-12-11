using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algos
{
    public class Events
    {
        public event EventHandler<string> OnMessageReceived;

        public void DoWork()
        {
            var reuslt = "Hello, World!";
            OnMessageReceived?.Invoke(this, reuslt);
        }
    }

    public class EventHandlerExample
    {
        public void Show()
        {
            Events events = new Events();
            events.OnMessageReceived += HandleMessageReceived;
            events.DoWork();
        }
        private void HandleMessageReceived(object sender, string message)
        {
            Console.WriteLine("Message received: " + message);
        }
    }
}
