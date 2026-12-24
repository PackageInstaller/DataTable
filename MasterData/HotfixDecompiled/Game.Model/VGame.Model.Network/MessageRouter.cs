namespace VGame.Model.Network
{
	public class MessageRouter : Entity, IAwake
	{
		public const float WEAK_NET_KEEP_TIME = 120f;

		public Dictionary<uint, NetworkMessageHandle> normalCallbacks = new Dictionary<uint, NetworkMessageHandle>(50);

		public uint currentSerial = (uint)ExprUtility.Multiply((-996003215), (1729716958));

		public int defaultConnID = -1;

		public float currentTime;

		public uint dispatchSerial;

		public Dictionary<uint, CmdCacheInfo> cmdSerialCache = new Dictionary<uint, CmdCacheInfo>();

		public Dictionary<uint, SendMessageArgument> argDicts = new Dictionary<uint, SendMessageArgument>();

		public List<SendMessageArgument> deleteArgs = new List<SendMessageArgument>();

		public int networkRequestLoadingCode = -1;

		public Func<bool> IsPopNetError { get; set; }

		public Func<bool> IsReconnecting { get; set; }

		public Action<int> ShowRequestLoading { get; set; }

		public Action<int> HideRequestLoading { get; set; }

		public Dictionary<uint, NetworkMessageHandle> NormalCallbacks => normalCallbacks;

		public int DefaultConnID
		{
			get
			{
				return defaultConnID;
			}
			set
			{
				defaultConnID = value;
			}
		}

		public uint CurrentDispatchSerial => dispatchSerial;

		public uint CurrentSerial => currentSerial;
	}
}
