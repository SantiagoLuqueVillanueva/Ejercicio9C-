using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Ejercicio9
{
    public partial class Ejercicio2 : Window
    {
        public Ejercicio2()
        {
            InitializeComponent();

            Grid grid = new Grid();

            Button boton = new Button();
            boton.FontWeight = FontWeights.Bold;
            boton.Width = 250;
            boton.Height = 60;

            WrapPanel panel = new WrapPanel();

            TextBlock t1 = new TextBlock();
            t1.Text = "Verde ";
            t1.Foreground = Brushes.Green;

            TextBlock t2 = new TextBlock();
            t2.Text = "Azul ";
            t2.Foreground = Brushes.Blue;

            TextBlock t3 = new TextBlock();
            t3.Text = "Sin formato";

            panel.Children.Add(t1);
            panel.Children.Add(t2);
            panel.Children.Add(t3);

            boton.Content = panel;
            grid.Children.Add(boton);
            this.Content = grid;
        }
    }
}