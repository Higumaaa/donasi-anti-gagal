using System;
using System.Windows.Forms;

namespace form_donasi_online   // ⚠️ ini harus sama dengan namespace di Form1.cs & Form1.Designer.cs
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Jalankan Form1
            Application.Run(new Form1());
        }
    }
}
