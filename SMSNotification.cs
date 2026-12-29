using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDP
{
    internal class SMSNotification : INotification
    {
        public void send(string message)
        {
            Console.WriteLine($"SMS: {message}");
        }

        public void Send(string v)
        {
            throw new NotImplementedException();
        }
    }
}
