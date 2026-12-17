using System.Windows;
using System.Windows.Input;

namespace FlashCopier;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        MouseEnter += Window_MouseEnter;
        MouseLeave += Window_MouseLeave;
    }

    private void Window_MouseEnter(object sender, MouseEventArgs e)
    {
        StatusText.Text = "Cursor dentro de la ventana de FlashCopier.";
    }

    private void Window_MouseLeave(object sender, MouseEventArgs e)
    {
        StatusText.Text = "Cursor fuera de la ventana de FlashCopier.";
    }

    private void TestButton_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "FlashCopier WPF ejecutándose correctamente.";
    }
}
