using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Programmer : Colleague
{
    public Programmer(Mediator mediator)
        : base(mediator, "Програміст")
    { }

    public override void Notify(string message)
    {
        MessageReceived?.Invoke($"[Програміст отримав]: {message}");
    }

    public event Action<string> MessageReceived;
}
