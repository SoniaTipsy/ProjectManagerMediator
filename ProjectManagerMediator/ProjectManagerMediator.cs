using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class TeamMediator : Mediator
{
    public Customer Customer { get; set; }
    public Programmer Programmer { get; set; }
    public Tester Tester { get; set; }

    public override void Send(string message, Colleague sender)
    {
        if (sender == Customer)
        {
            Programmer.Notify("Нове замовлення: " + message);
        }
        else if (sender == Programmer)
        {
            Tester.Notify("Продукт готовий до тестування: " + message);
        }
        else if (sender == Tester)
        {
            Customer.Notify("Продукт протестовано: " + message);
        }
    }
}
