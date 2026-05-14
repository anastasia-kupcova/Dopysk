using System;
using System.Windows.Forms;
using VendingDesktop.Forms;

namespace VendingDesktop
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());  // ← было MainForm, стало LoginForm
        }
    }
}