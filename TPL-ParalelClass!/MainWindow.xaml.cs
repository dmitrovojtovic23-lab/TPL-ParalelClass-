using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TPL_ParalelClass_;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    UdpClient client;
    public MainWindow()
    {
        InitializeComponent();
        client = new UdpClient();
    }
    private void SendButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            string ip = IpTextBox.Text.Trim();
            int port = int.Parse(PortTextBox.Text.Trim());
            string message = MessageTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(message))
                return;

            IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);
            byte[] data = Encoding.Unicode.GetBytes(message);
            client.Send(data, data.Length, serverEndPoint);

            DialogPanel.Children.Add(new TextBlock
            {
                Text = $"{DateTime.Now:HH:mm} You: {message}",
                HorizontalAlignment = HorizontalAlignment.Right,
                FontSize = 14
            });

            IPEndPoint remoteIp = new IPEndPoint(IPAddress.Any, 0);
            data = client.Receive(ref remoteIp);
            string response = Encoding.Unicode.GetString(data);

            DialogPanel.Children.Add(new TextBlock
            {
                Text = $"{DateTime.Now:HH:mm} Server: {response}",
                HorizontalAlignment = HorizontalAlignment.Left,
                FontSize = 14
            });

            MessageTextBox.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}