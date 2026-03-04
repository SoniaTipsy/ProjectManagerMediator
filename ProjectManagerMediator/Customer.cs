using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Customer : Colleague
{
    public Customer(Mediator mediator)
        : base(mediator, "Замовник")
    { }

    public override void Notify(string message)
    {
        MessageReceived?.Invoke($"[Замовник отримав]: {message}");
    }

    public event Action<string> MessageReceived;
}