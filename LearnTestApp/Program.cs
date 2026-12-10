using System;
using System.Windows.Forms;
using LearnTestApp.Forms;
using Application = System.Windows.Forms.Application;

namespace LearnTestApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AuthForm());
        }
    }
}
