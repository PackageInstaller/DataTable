namespace VGame.Model.Network
{
	public class GCloudConnection : Entity, IAwake
	{
		public static string LastConnectUrl = "";

		public readonly Queue<byte[]> cachedMessage = new Queue<byte[]>();

		public IConnector connector;

		public int failedCount;

		public string failedHost;

		public string host = "";

		public bool isHttpDns;

		public readonly int maxReceiveBufferSize = ExprUtility.Xor((2139387043), (2139452579));

		public string openId;

		public byte[] outheadArr = new byte[ClientHead.HeadLength];

		public string port = "";

		public string proto = "tcp://";

		public NetStream receiveStream;

		public int ResetReceiveBufferSize = 16384;

		public string url = "";

		public MemoryStream messageStream = new MemoryStream();

		public byte[] recieveBuffer;

		public static string LastErrorDetail = "";

		public bool isGoToLogin;

		public bool isConnected;

		public bool isConnecting;

		public EndpointConfig Config
		{
			get
			{
				return NetTransportComponent.EPConfig;
			}
			set
			{
				((EndpointConfig)(NetTransportComponent.EPConfig)).setValue((EndpointConfig)(value));
			}
		}

		public int DisconnectError { get; set; }

		public bool HasCachedMessage => cachedMessage.Count > 0;

		public int ID { get; set; } = -1;

		public uint SERIAL_OFFSET
		{
			get
			{
				int num = 1;
				Func<uint> func = default;
				while (true)
				{
					switch (num)
					{
					case 3:
					{
						Func<uint> func2 = ((GCloudConnection)(this)).GetSerialOffset;
						if (func2 == null)
						{
							func = func2;
							num = 0;
						}
						else
						{
							func = func2;
							num = 2;
						}
						break;
					}
					case 0:
						return (uint)(0);
					case 4:
						return (uint)(0);
					default:
						num = ((((GCloudConnection)(this)).ID < 10000) ? 4 : 3);
						break;
					case 2:
						return func();
					}
				}
			}
		}

		public bool IsConnected => isConnected;

		public long ConnectionVersion { get; set; }

		public bool IsConnecting => isConnecting;

		public OnConnectedDelegate OnConnectedCallback { get; set; }

		public OnConnectTimeout OnConnectTimeout { get; set; }

		public OnDatagramArriveDelegate OnDatagramArrive { get; set; }

		public OnDisconnectedDelegate OnDisconnectedCallback { get; set; }

		public OnConnectErrorDelegate OnErrorCallback { get; set; }

		public OnTokenTimeoutDelegate OnTokenTimeout { get; set; }

		public Action<IConnector> SetupAuth { get; set; }

		public System.Action OnAuthenticated { get; set; }

		public Action<ConnectorState, ConnectorResult> OnStateChangedNotify { get; set; }

		public Func<uint> GetSerialOffset { get; set; }

		public unsafe string URL
		{
			get
			{
				return url;
			}
			set
			{
				url = value;
				string text = "";
				PathUtils.SplitUrl((string)(url), out proto, out host, out port, out *(string*)((UIntPtr)(&text)));
			}
		}
	}
}
