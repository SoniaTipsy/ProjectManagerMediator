using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Tester : Colleague
{
    public Tester(Mediator mediator)
        : base(mediator, "Тестувальник")
    { }

    public override void Notify(string message)
    {
        MessageReceived?.Invoke($"[Тестувальник отримав]: {message}");
    }

    public event Action<string> MessageReceived;
}
