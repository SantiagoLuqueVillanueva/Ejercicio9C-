using System;
using System.Windows;

namespace Ejercicio9
{
    public partial class Ejercicio7 : Window
    {
        public Ejercicio7()
        {
            InitializeComponent();
        }

        // Opción 1: sin capturar. La excepción cierra la aplicación de golpe.
        private void BotonSinCaptura_Click(object sender, RoutedEventArgs e)
        {
            int[] numeros = new int[3];
            numeros[5] = 10; // posición mayor que la máxima
        }

        // Opción 2: capturando la excepción con try/catch.
        private void BotonConCaptura_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int[] numeros = new int[3];
                numeros[5] = 10; // posición mayor que la máxima
            }
            catch (IndexOutOfRangeException ex)
            {
                MessageBox.Show("Excepción capturada: " + ex.Message);
            }
        }
    }
}
