using System;
using System.Windows.Forms;

namespace PropSheetHostWithAttributteEditor
{
    internal static class Program
    {
        public static readonly TimeSpan LdapTimeout = new TimeSpan(0, 0, 5);
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain());
        }
    }
}
