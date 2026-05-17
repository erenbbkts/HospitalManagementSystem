using System;
using System.Windows.Forms;
using HospitalManagementSystem.UI;

namespace HospitalManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}