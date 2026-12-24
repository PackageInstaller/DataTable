namespace VGame.Model.Network
{
	public class NetTransportComponent : Entity, IProxy, IAwake, IUpdate
	{
		public static LogNetHandler LogNetHandler;

		public static EndpointConfig EPConfig = new EndpointConfig();

		public static bool isOldNet = (byte)(0) != 0;

		public static bool _fix_udpate = (byte)(0) != 0;

		public static uint LoginCmdId = (uint)(0);

		public static bool HasLoginCmd = (byte)(0) != 0;

		public Dictionary<int, Type> CONNECTION_CLS_TYPES = new Dictionary<int, Type>();

		public Dictionary<int, GCloudConnection> _connectionDict;

		public List<GCloudConnection> _connectionsArr;

		public GCloudConnection _defaultConn;

		public MessageTypeProvider _typeProvider;

		public MessageRouter _router;

		public MessageQueue _messageQueue;

		public ClientHead _recentHead;

		public ClientHead _send_head = new ClientHead();

		public byte[] HeadBuffer = new byte[ClientHead.HeadLength];

		public MemoryStream ReceiveMessageStream = new MemoryStream();

		public MemoryStream sendMessageBodyStream = new MemoryStream();

		private int _zoneId;

		public Dictionary<uint, uint> _dictConnMsgID = new Dictionary<uint, uint>();

		public List<uint> _listConnOffsets = new List<uint>();

		public MemoryStream SendMessageBodyStream => sendMessageBodyStream;

		public int ZoneId
		{
			get
			{
				return _zoneId;
			}
			set
			{
				_zoneId = value;
			}
		}

		public static void RegisterLoginCmd(uint cmdId)
		{
			LoginCmdId = cmdId;
			HasLoginCmd = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}
	}
}
