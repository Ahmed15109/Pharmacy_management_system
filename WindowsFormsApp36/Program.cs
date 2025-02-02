using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp36
{
    public static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static public int emp_id = 0;
        [STAThread]
        static void Main()
        {

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Select());
        }
    }
}
