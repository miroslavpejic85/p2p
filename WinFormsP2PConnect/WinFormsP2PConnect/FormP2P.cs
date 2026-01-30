using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Serialization;

using WinFormsP2PConnect.StreamingDesktop;
using WinFormsP2PConnect.StreamLibrary;
using WinFormsP2PConnect.StunClientEndPoint;
using WinFormsP2PConnect.UdtSharpLib;

namespace WinFormsP2PConnect
{
    public partial class FormP2P : Form
    {
        private readonly string _StunServersJson = Directory.GetCurrentDirectory() + "\\StunServers.json";
        public FormP2P()
        {
            InitializeComponent();
            GlobalVariables.Root = this;
            Control.CheckForIllegalCrossThreadCalls = false;
            table1.Columns = new AntdUI.ColumnCollection {
                new AntdUI.ColumnCheck("check").SetFixed(),
                new AntdUI.Column("Server", "服务器").SetFixed(),
                new AntdUI.Column("Port", "端口号").SetAlign(),
                new AntdUI.Column("btns", "操作").SetFixed().SetWidth("auto"),
            };
            table1.EditMode = AntdUI.TEditMode.DoubleClick;
            table1.VirtualMode = true;
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            myname = Environment.UserName;
            select_dspeed.SelectedIndex = 2;
            CheckDataGridView();
            GetEndPoint();
        }
        private void CheckDataGridView()
        {
            List<StunServer> stunServers = new List<StunServer>();
            if (File.Exists(_StunServersJson))
            {
              
                // Read data from StunServersJson
                Array StunServers = StunServer.GetStunServersFromFile(_StunServersJson);
                if (StunServers.Length > 0)
                {
                   
                    foreach (var stundata in StunServer.GetStunServersFromFile(_StunServersJson))
                    {
                        stunServers.Add(stundata);
                    }
                  
                }
                else
                {
                    stunServers.Add(new StunServer
                    {
                        Server = "stun.l.google.com",
                        Port = 19302,
                    });
                }
            }
            else
            {
                // Save data from dataGridView to StunServersJson
                stunServers.Add(new StunServer
                {
                    Server = "stun.l.google.com",
                    Port = 19302,
                });
                SaveDataToJsoin();
            }
            table1.DataSource = stunServers;
        }
        static Random r = new Random();
        private void GetEndPoint()
        {
            int newPort = r.Next(49152, 65535);
            socket.Bind(new IPEndPoint(IPAddress.Any, newPort));

            P2pEndPoint p2pEndPoint = GetExternalEndPoint(socket);

            if (p2pEndPoint == null)
                return;

            // txtmyHost.Text = Functions.Base64Encode(p2pEndPoint.External.ToString());
            input_MyWanIP.Text = p2pEndPoint.External.ToString();
            Clipboard.SetText(p2pEndPoint.External.ToString());
            string localendpoint = p2pEndPoint.Internal.ToString();
            string[] words = localendpoint.Split(':');
            // txtLocalHost.Text = Functions.Base64Encode(GetPhysicalIPAdress() + ":" + words[1]);
            input_MyLanIp.Text = GetPhysicalIPAdress() + ":" + words[1];
        }
        private string GetPhysicalIPAdress()
        {
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                var addr = ni.GetIPProperties().GatewayAddresses.FirstOrDefault();
                if (addr != null && !addr.Address.ToString().Equals("0.0.0.0"))
                {
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 || ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
                    {
                        foreach (UnicastIPAddressInformation ip in ni.GetIPProperties().UnicastAddresses)
                        {
                            if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                            {
                                return ip.Address.ToString();
                            }
                        }
                    }
                }
            }
            return String.Empty;
        }
        public class StunServer : AntdUI.NotifyProperty
        {
            bool _check = false;
            public bool check
            {
                get => _check;
                set
                {
                    if (_check == value) return;
                    _check = value;
                    OnPropertyChanged();
                }
            }

            string _server;
            public string Server
            {
                get => _server;
                set
                {
                    if (_server == value) return;
                    _server = value;
                    OnPropertyChanged();
                }
            }
            int _port;
            public int Port
            {
                get => _port;
                set
                {
                    if (_port == value) return;
                    _port = value;
                    OnPropertyChanged();
                }
            }
            public AntdUI.CellLink[] btns
            {
                get => new AntdUI.CellLink[]
                    {
                         new AntdUI.CellButton("btnEdit", "编辑", AntdUI.TTypeMini.Primary),
                         new AntdUI.CellButton("btnDelete", "删除", AntdUI.TTypeMini.Error),
                    };
            }
            /// <summary>
            /// Loads list of Stun Servers from a local file path.
            /// </summary>
            /// <param name="filePath">Full path to the local Stun Server list (.JSON). Example: C:\Users\Administrator\Downloads\StunServers.json</param>
            /// <returns>An array of 'StunServer' objects.</returns>
            public static StunServer[] GetStunServersFromFile(string filePath)
            {
                string _json = System.IO.File.ReadAllText(filePath);
                return System.Text.Json.JsonSerializer.Deserialize<StunServer[]>(_json);
            }

            /// <summary>
            /// Save the list of Stun Servers to the local file path.
            /// </summary>
            /// <param name="StunServer">Stun Server lists</param>
            /// <param name="filePath">Full path to the local Stun Server list (.JSON). Example: C:\Users\Administrator\Downloads\StunServers.json</param>
            /// <returns>Bool true/false</returns>
            public static bool WriteStunServersToFile(List<StunServer> StunServer, string filePath)
            {
                string JSONString = System.Text.Json.JsonSerializer.Serialize(StunServer, new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                });
                File.WriteAllText(filePath, JSONString);
                return true;
            }

            /// <summary>
            /// Loads list of Stun Servers from an HTTP/HTTPS URL.
            /// </summary>
            /// <param name="fileUrl">Full URL to the Stun Server list (.JSON). Example: "https://raw.github.com/username/repo/files/StunServers.json"</param>
            /// <returns>An array of 'StunServer' objects.</returns>
            public static StunServer[] GetStunServersFromUrl(string fileUrl)
            {
                string _json;
                using (System.Net.WebClient wc = new System.Net.WebClient())
                {
                    _json = wc.DownloadString(fileUrl);
                }
                return System.Text.Json.JsonSerializer.Deserialize<StunServer[]>(_json);
            }

            /// <summary>
            /// Loads list of Stun Servers from a pre-populated JSON string.
            /// </summary>
            /// <param name="json">A string, in JSON format, containing an array of Stun Server objects.</param>
            /// <returns>An array of 'StunServer' objects.</returns>
            public static StunServer[] GetStunServersFromJson(string json)
            {
                return System.Text.Json.JsonSerializer.Deserialize<StunServer[]>(json);
            }
        }
        private void button_Save_Click(object sender, EventArgs e)
        {
            SaveDataToJsoin();
        }

        private void SaveDataToJsoin()
        {
            var ListJsonStunServers = new List<StunServer>();
            if (table1.DataSource == null && File.Exists(_StunServersJson))
            {
                File.Delete(_StunServersJson);
                ListJsonStunServers.Add(new StunServer()
                {
                    Server = "stun.l.google.com",
                    Port = 19302
                });
                this.table1.DataSource = ListJsonStunServers;
            }
            if (table1.DataSource is List<StunServer> tableDatas)
            {
                foreach (var itemData in tableDatas)
                {
                    if (itemData.Server != null && !string.IsNullOrWhiteSpace(itemData.Server) && itemData.Port != null && itemData.Port > 0)
                    {
                        var _stun = new StunServer
                        {
                            Server = itemData.Server,
                            Port = itemData.Port,
                        };
                        ListJsonStunServers.Add(_stun);
                    }
                }
            }

            StunServer.WriteStunServersToFile(ListJsonStunServers, _StunServersJson);
            MessageBox.Show("禁用服务器列表”已保存至: " + _StunServersJson);
        }

        private void button_Delete_Click(object sender, EventArgs e)
        {
            if (table1.DataSource is List<StunServer> tableDatas)
            {
                var selectUserDatas = tableDatas.Where(x => x.check).ToList();
                foreach (var itemData in selectUserDatas)
                {
                    tableDatas.Remove(itemData);
                }
                CheckJsonFile();
            }
        }
        private void CheckJsonFile()
        {
            if (File.Exists(_StunServersJson))
            {
                File.Delete(_StunServersJson);
            }
        }

        private void button_CopyWanIp_Click(object sender, EventArgs e)
        {
            if (input_MyWanIP.Text != "")
            {
                Clipboard.SetText(input_MyWanIP.Text);
            }
        }

        private void button_CopyLanIp_Click(object sender, EventArgs e)
        {
            if (input_MyLanIp.Text != "")
            {
                Clipboard.SetText(input_MyLanIp.Text);
            }
        }



        private void button_Paste_Click(object sender, EventArgs e)
        {
            input_PeerIP.Text = Clipboard.GetText();
            Clipboard.SetText(input_MyWanIP.Text);
            if (input_MyWanIP.Text == input_PeerIP.Text || input_MyLanIp.Text == input_PeerIP.Text)
            {
                input_PeerIP.Text = "";
                MessageBox.Show("请将“远程主机：端口”改为“第三方主机：端口”，而不是“您的”。");
            }
        }
        Thread thread;
        private void button_Connect_Click(object sender, EventArgs e)
        {
            thread = new Thread(() => connect());
            thread.Start();
            input_PeerIP.ReadOnly = true;
            button_Connect.Enabled = false;
        }
        Socket socket = new Socket(
               AddressFamily.InterNetwork,
               SocketType.Dgram, ProtocolType.Udp);
        UdtSocket connection;
        private void connect()
        {
            try
            {
                string remoteIp;
                int remotePort;

                // string peer = Functions.Base64Decode(txtRemoteIP.Text);
                string peer = input_PeerIP.Text;
                if (string.IsNullOrEmpty(peer))
                {
                    MessageBox.Show("无效的 IP：端口输入错误");
                    button_Connect.Enabled = true;
                    return;
                }
                // try again to connect to external to "reopen" port
                GetExternalEndPoint(socket);
                ParseRemoteAddr(peer, out remoteIp, out remotePort);
                connection = PeerConnect(socket, remoteIp, remotePort);

                if (connection == null)
                {
                    label_Idle.Invoke((MethodInvoker)(() => label_Idle.ForeColor = Color.Red));
                    label_Idle.Invoke((MethodInvoker)(() => label_Idle.Text = "无法建立 P2P 连接 " + remoteIp));
                    return;
                }
                try
                {
                    Thread t = new Thread(new ParameterizedThreadStart(SenderReceiver.Run));
                    t.Start(connection);
                }
                catch (System.IO.IOException e1)
                {
                    chatList1.Invoke((MethodInvoker)(() => chatList1.AddToBottom(new AntdUI.Chat.TextChatItem("连接错误: " + e1.Message, null, "本地"))));

                }
            }
            catch (System.IO.IOException e2)
            {
                chatList1.Invoke((MethodInvoker)(() => chatList1.AddToBottom(new AntdUI.Chat.TextChatItem("连接错误: " + e2.Message, null, "本地"))));
            }
        }
        class P2pEndPoint
        {
            internal IPEndPoint External;
            internal IPEndPoint Internal;
        }
        private P2pEndPoint GetExternalEndPoint(Socket socket)
        {
            List<Tuple<string, int>> stunServers = new List<Tuple<string, int>>();

            // Read Stun Servers from dataGridView
            if (table1.DataSource is List<StunServer> tableDatas)
            {
                foreach (var itemData in tableDatas)
                {
                    if (!string.IsNullOrWhiteSpace(itemData.Server) && itemData.Port > 0)
                    {
                        stunServers.Add(new Tuple<string, int>(itemData.Server, itemData.Port));
                    }
                }

            }

            // https://gist.github.com/zziuni/3741933

            // stunServers.Add(new Tuple<string, int>("stun.l.google.com", 19302));

            Console.WriteLine("联系 STUN 服务器以获取您的 IP 地址");

            foreach (Tuple<string, int> server in stunServers)
            {
                string host = server.Item1;
                int port = server.Item2;

                StunResult externalEndPoint = StunClient.Query(host, port, socket);

                if (externalEndPoint.NetType == StunNetType.UdpBlocked)
                {
                    continue;
                }

                Console.WriteLine("您的防火墙版本是 {0}", externalEndPoint.NetType.ToString());

                return new P2pEndPoint()
                {
                    External = externalEndPoint.PublicEndPoint,
                    Internal = (socket.LocalEndPoint as IPEndPoint)
                };
            }

            MessageBox.Show("您的外部 IP 无法获取。未能找到可用的 STUN 服务器。 :-( ");
            return null;
        }

        static void ParseRemoteAddr(string addr, out string remoteIp, out int port)
        {
            string[] split = addr.Split(':');

            remoteIp = split[0];
            port = int.Parse(split[1]);
        }

        bool bConnected = false;
        public UdtSocket PeerConnect(Socket socket, string remoteAddr, int remotePort)
        {
            bConnected = false;
            SenderReceiver.isConnected = false;
            int retry = 0;

            UdtSocket client = null;

            while (!bConnected)
            {
                try
                {
                    int sleepTimeToSync = 1;

                    label_Idle.Invoke((MethodInvoker)(() => label_Idle.ForeColor = Color.Black));
                    label_Idle.Invoke((MethodInvoker)(() => label_Idle.Text = "Waiting " + sleepTimeToSync + "  sec to sync with other peer"));
                    Thread.Sleep(sleepTimeToSync * 1000);

                    GetExternalEndPoint(socket);

                    if (client != null)
                        client.Close();

                    client = new UdtSocket(socket.AddressFamily, socket.SocketType);
                    client.Bind(socket);

                    retry++;
                    label_Idle.Invoke((MethodInvoker)(() => label_Idle.ForeColor = Color.Black));
                    label_Idle.Invoke((MethodInvoker)(() => label_Idle.Text = retry + " Trying to connect to " + remoteAddr + ":" + remotePort));

                    client.Connect(new IPEndPoint(IPAddress.Parse(remoteAddr), remotePort));

                    label_Idle.Invoke((MethodInvoker)(() => label_Idle.ForeColor = Color.DarkGreen));
                    label_Idle.Invoke((MethodInvoker)(() => label_Idle.Text = "Connected successfully to " + remoteAddr + ":" + remotePort));

                    SenderReceiver.isConnected = true;
                    bConnected = true;
                }
                catch (Exception e)
                {
                    label_Idle.Invoke((MethodInvoker)(() => label_Idle.ForeColor = Color.Red));
                    label_Idle.Invoke((MethodInvoker)(() => label_Idle.Text = e.Message.Replace(Environment.NewLine, ". ")));
                }
            }
            return client;
        }

        private void button_Send_Click(object sender, EventArgs e)
        {
            if (richTextBox_Msg.Text != "")
            {
                if (bConnected == true)
                {
                    Writetxtchatrom("Blue", richTextBox_Msg.Text);
                    SenderReceiver.SendMessage("c|" + richTextBox_Msg.Text);
                    richTextBox_Msg.Text = "";
                }
                else
                {
                    MessageBox.Show("You are not connected to peer endpoint");
                }
            }
            else
            {
                MessageBox.Show("Nothing write to send!");
            }
        }
        public string myname = "Me";
        public string peername = "Peer";
        public void Writetxtchatrom(string color, string msg)
        {
            try
            {
                string time = DateTime.Now.ToString("hh:mm");

                if (color == "Blue")
                {
                    chatList1.AddToBottom(new AntdUI.Chat.TextChatItem(msg, null, myname + " [" + time + "]: ") { Me = true });
                }
                else if (color == "Green")
                {
                    chatList1.AddToBottom(new AntdUI.Chat.TextChatItem(msg, null, peername + " [" + time + "]: "));
                }
                else if (color == "Red")
                {
                    chatList1.AddToBottom(new AntdUI.Chat.TextChatItem(msg, null, peername + " [" + time + "]: "));
                }
            }
            catch
            {
            }
        }

        private void button_Desktop_Click(object sender, EventArgs e)
        {
            if (bConnected == true)
            {
                var myForm = new pDesktop();
                myForm.Show();

                RemoteDesktop.UnsafeMotionCodec = new UnsafeStreamCodec(RemoteDesktop.DesktopQuality, true);
                SenderReceiver.SendMessage("openp2pDesktop|");
                GlobalVariables.Root.EnableButtonRdp(false);
            }
            else
            {
                MessageBox.Show("您未与对等端点建立连接。");
            }
        }

        public void EnableButtonRdp(bool truefalse)
        {
            this.button_Desktop.Enabled = truefalse;
        }

        private void checkbox_StreachDesktop_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            if (RemoteDesktop.DesktopRunning == true)
            {
                if (checkbox_StreachDesktop.Checked == true)
                {
                    GlobalVariables.p2pDesktop.ControlStreach(true);
                }
                else
                {
                    GlobalVariables.p2pDesktop.ControlStreach(false);
                }
            }
        }

        private void select_dspeed_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            if (bConnected == true)
            {
                SenderReceiver.SendMessage("ds|" + select_dspeed.Text);
            }
        }


        public void EnableStreach(bool sino)
        {
            checkbox_StreachDesktop.Enabled = sino;
        }
        public void EnableDSpeed(bool sino)
        {
            select_dspeed.Enabled = sino;
        }
        private delegate void PlaceString(string item);
        public void WriteFPS(string item)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new PlaceString(this.WriteFPS), new object[] { item });
                }
                else
                {
                    this.label_FPS.Text = item;
                }
            }
            catch
            {
            }
        }
        public void WriteKB(string item)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new PlaceString(this.WriteKB), new object[] { item });
                }
                else
                {
                    this.label_FSIZE.Text = item;
                }
            }
            catch
            {
            }
        }
    }
}
