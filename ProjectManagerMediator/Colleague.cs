using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public abstract class Colleague
{
    protected Mediator mediator;

    public string Name { get; }

    protected Colleague(Mediator mediator, string name)
    {
        this.mediator = mediator;
        Name = name;
    }

    public virtual void Send(string message)
    {
        mediator.Send(message, this);
    }

    public abstract void Notify(string message);
}
