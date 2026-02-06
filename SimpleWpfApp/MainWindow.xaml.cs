using System.Windows;
using System.Windows.Automation;

namespace SimpleWpfApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        var name = (UserNameTextBox.Text ?? string.Empty).Trim();
        var text = string.IsNullOrWhiteSpace(name)
            ? "Hello!"
            : $"Hello, {name}!";

        ResultLabel.Content = text;

        // Update UIA Name so automation can read it reliably via element.Name.
        AutomationProperties.SetName(ResultLabel, text);
    }
}
