using System;
using System.Windows.Forms;

namespace Pantalla1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Form1());
            Application.Run(new Form2());
        }
    }
}
