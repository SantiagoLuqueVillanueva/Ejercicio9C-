using System.Diagnostics;
using System.Windows;
using System.Windows.Navigation;

namespace Ejercicio9
{
    public partial class Ejercicio8 : Window
    {
        public Ejercicio8()
        {
            InitializeComponent();
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
        }
    }
}
