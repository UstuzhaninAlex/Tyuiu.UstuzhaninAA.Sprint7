using System;
using System.Windows.Forms;

namespace Tyuiu.UstuzhaninAA.Sprint7.Project.V11
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMainHr());
        }
    }
}
