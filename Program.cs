using System;
using System.Windows.Forms;

namespace InventoryManagerDB
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Standard WinForms initialization
            ApplicationConfiguration.Initialize();

            // Start the main form
            Application.Run(new Form1());
        }
    }
}