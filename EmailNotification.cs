using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDP
{
    internal class EmailNotification : INotification
    {
        public void send(string message)
        {
            Console.WriteLine($"Email Notification: {message}");
        }

        public void Send(string v) => throw new NotImplementedException();
    }
}
