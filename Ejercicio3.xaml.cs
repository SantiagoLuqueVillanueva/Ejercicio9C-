using System.Windows;

namespace Ejercicio9
{
    public partial class Ejercicio3 : Window
    {
        public Ejercicio3()
        {
            InitializeComponent();
        }

        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Click en el botón (primero se ejecuta el del botón)");
            // No ponemos e.Handled = true, así el evento sigue subiendo al StackPanel
        }

        private void StackPanel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Evento Button.Click (tipo Bubbling): el evento nace en el botón " +
                            "y va subiendo por el árbol hasta llegar al contenedor, el StackPanel.");
        }
    }
}
