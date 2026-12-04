
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Windows.Forms;

namespace LAN_STREAM
{
    public partial class ChatServer : Form
    {
        private TcpListener server;

        private bool isRunning = false;

        // Lưu danh sách Client đang kết nối
        private ConcurrentDictionary<TcpClient, string> clients =
            new ConcurrentDictionary<TcpClient, string>();

        public ChatServer()
        {
            InitializeComponent();

            // Gắn sự kiện các nút
            btnStart.Click += btnStart_Click;
            btnStop.Click += btnStop_Click;
        }

        // ==============================
        // 1. KHỞI ĐỘNG SERVER
        // ==============================
        private async void btnStart_Click(object sender, EventArgs e)
        {
            int port;

            if (!int.TryParse(txtPort.Text, out port) ||
                port < 1 || port > 65535)
            {
                MessageBox.Show("Port không hợp lệ!");
                return;
            }

            try
            {
                server = new TcpListener(IPAddress.Any, port);

                server.Start();

                isRunning = true;

                btnStart.Enabled = false;
                btnStop.Enabled = true;
                txtPort.Enabled = false;

                // Lấy IP LAN
                string ip = "Không tìm thấy";

                foreach (IPAddress address in
                    Dns.GetHostAddresses(Dns.GetHostName()))
                {
                    if (address.AddressFamily ==
                        AddressFamily.InterNetwork &&
                        !IPAddress.IsLoopback(address))
                    {
                        ip = address.ToString();
                        break;
                    }
                }

                lbIP.Text = "IP LAN: " + ip;

                lbStatusLeft.Text =
                    "FPS: 0 | Trạng thái: Đang chờ Client";

                MessageBox.Show(
                    "Server đã khởi động!\n" +
                    "IP: " + ip + "\n" +
                    "Port: " + port
                );

                // Chờ Client kết nối
                await AcceptClientsAsync();
            }
            catch (Exception ex)
            {
                if (isRunning)
                    MessageBox.Show("Lỗi Server: " + ex.Message);

                StopServer();
            }
        }

        // ==============================
        // 2. CHẤP NHẬN CLIENT
        // ==============================
        private async Task AcceptClientsAsync()
        {
            while (isRunning)
            {
                try
                {
                    TcpClient client =
                        await server.AcceptTcpClientAsync();

                    if (!isRunning)
                    {
                        client.Close();
                        break;
                    }

                    string address =
                        client.Client.RemoteEndPoint.ToString();

                    clients.TryAdd(client, address);

                    // Cập nhật giao diện
                    dgvClients.Rows.Add(
                        dgvClients.Rows.Count + 1,
                        address,
                        "Đã kết nối"
                    );

                    lbClientCount.Text =
                        "Số Client: " + clients.Count;

                    // Theo dõi Client
                    MonitorClientAsync(client);
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (SocketException)
                {
                    if (!isRunning)
                        break;
                }
                catch (Exception ex)
                {
                    if (isRunning)
                        MessageBox.Show(ex.Message);

                    break;
                }
            }
        }

        // ==============================
        // 3. THEO DÕI CLIENT
        // ==============================
        private async void MonitorClientAsync(TcpClient client)
        {
            string address = clients[client];

            try
            {
                NetworkStream stream = client.GetStream();

                byte[] buffer = new byte[1024];

                while (true)
                {
                    int count = await stream.ReadAsync(
                        buffer, 0, buffer.Length
                    );

                    // Client ngắt kết nối
                    if (count == 0)
                        break;
                }
            }
            catch
            {
                // Client mất kết nối
            }
            finally
            {
                string removedAddress;

                clients.TryRemove(client, out removedAddress);

                client.Close();

                if (!IsDisposed && IsHandleCreated)
                {
                    try
                    {
                        BeginInvoke(new Action(() =>
                        {
                            for (int i = dgvClients.Rows.Count - 1;
                                 i >= 0; i--)
                            {
                                if (dgvClients.Rows[i].Cells[1].Value != null &&
                                    dgvClients.Rows[i].Cells[1].Value.ToString()
                                    == address)
                                {
                                    dgvClients.Rows.RemoveAt(i);
                                    break;
                                }
                            }

                            // Đánh lại STT
                            for (int i = 0;
                                 i < dgvClients.Rows.Count; i++)
                            {
                                dgvClients.Rows[i].Cells[0].Value = i + 1;
                            }

                            lbClientCount.Text =
                                "Số Client: " + clients.Count;
                        }));
                    }
                    catch { }
                }
            }
        }

        // ==============================
        // 4. DỪNG SERVER
        // ==============================
        private void btnStop_Click(object sender, EventArgs e)
        {
            StopServer();
        }

        private void StopServer()
        {
            isRunning = false;

            if (server != null)
            {
                server.Stop();
                server = null;
            }

            // Đóng tất cả Client
            foreach (TcpClient client in clients.Keys)
            {
                try
                {
                    client.Close();
                }
                catch { }
            }

            clients.Clear();

            dgvClients.Rows.Clear();

            lbClientCount.Text = "Số Client: 0";

            lbStatusLeft.Text =
                "FPS: 0 | Trạng thái: Chưa phát";

            btnStart.Enabled = true;
            btnStop.Enabled = false;
            txtPort.Enabled = true;
        }

        // ==============================
        // 5. ĐÓNG FORM
        // ==============================
        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            StopServer();

            base.OnFormClosing(e);
        }

        // Các sự kiện có sẵn trong Designer
        private void lbNguon_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void picPreview_Click(object sender, EventArgs e)
        {
        }
    }
}
