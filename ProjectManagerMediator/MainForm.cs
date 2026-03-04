using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectManagerMediator
{
    public partial class MainForm : Form
    {
        private TeamMediator mediator;
        private Customer customer;
        private Programmer programmer;
        private Tester tester;
        public MainForm()
        {
            InitializeComponent();
            InitializeMediatorSystem();
        }
        private void InitializeMediatorSystem()
        {
            mediator = new TeamMediator();

            customer = new Customer(mediator);
            programmer = new Programmer(mediator);
            tester = new Tester(mediator);

            mediator.Customer = customer;
            mediator.Programmer = programmer;
            mediator.Tester = tester;

            customer.MessageReceived += AddToLog;
            programmer.MessageReceived += AddToLog;
            tester.MessageReceived += AddToLog;
        }

        private void AddToLog(string message)
        {
            txtLog.AppendText(message + Environment.NewLine);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            customer.Send(txtMessage.Text);
        }

        private void btnProgrammer_Click(object sender, EventArgs e)
        {
            programmer.Send(txtMessage.Text);
        }

        private void btnTester_Click(object sender, EventArgs e)
        {
            tester.Send(txtMessage.Text);
        }
    }
}
