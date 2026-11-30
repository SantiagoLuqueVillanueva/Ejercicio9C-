using System.Windows;

namespace Ejercicio9
{
    public partial class VentanaLabel : Window
    {
        public VentanaLabel()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Gracias por contactar con nosotros");
        }
    }
}