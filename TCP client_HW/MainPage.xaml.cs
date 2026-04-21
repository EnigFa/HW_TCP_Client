using System.Net.Sockets;
using System.Text;

namespace TCP_client_HW
{
    public partial class MainPage : ContentPage
    {
        private TcpClient? _client;
        private NetworkStream? _stream;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void ButtonConnect_Clicked(object sender, EventArgs e)
        {
            string address = EntryAddress.Text?.Trim() ?? "localhost";
            string portText = EntryPort.Text?.Trim() ?? "5000";

            if (!int.TryParse(portText, out int port))
            {
                
                await DisplayAlertAsync("Error", "Invalid port number", "OK");
                return;
            }

            try
            {
                _client = new TcpClient();

                
                await _client.ConnectAsync(address, port);
                _stream = _client.GetStream();

                LogEditor.Text += $"Connected to {address}:{port}\n";

                ButtonConnect.IsEnabled = false;
                ButtonConnect.Text = "Connected";
                ButtonConnect.BackgroundColor = Colors.Gray;
                EntryMessage.IsEnabled = true;
                ButtonSend.IsEnabled = true;
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Connection Error", ex.Message, "OK");
            }
        }

        private async void ButtonSend_Clicked(object sender, EventArgs e)
        {
            if (_stream == null) return;

            string message = EntryMessage.Text?.Trim() ?? "";

            if (string.IsNullOrEmpty(message)) return;

            try
            {
                
                byte[] data = Encoding.UTF8.GetBytes(message + "\n");
                await _stream.WriteAsync(data, 0, data.Length);

                LogEditor.Text += $"Sent: {message}\n";

                
                byte[] buffer = new byte[1024];
                int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length);
                string response = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                LogEditor.Text += $"Server: {response}\n";

                EntryMessage.Text = "";
            }
            catch (Exception ex)
            {
                LogEditor.Text += $"Error: {ex.Message}\n";
            }
        }
    }
}