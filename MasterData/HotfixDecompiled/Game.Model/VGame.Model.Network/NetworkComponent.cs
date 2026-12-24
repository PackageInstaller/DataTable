namespace VGame.Model.Network
{
	public class NetworkComponent : Entity, IAwake, IStart, IDestroy
	{
		public const int MAX_RECONN_COUNT = 3;

		public bool isPopNetError;

		public bool isAppPaused;

		public float pauseStartTime;

		public const float FROZEN_GAP_THRESHOLD = 1f;

		public float lastNetUpdateTime = 943836882;

		public bool timeoutPopupShowing;

		public List<ETTask<NetTimeoutPopupResult>> timeoutPopupWaiters = new List<ETTask<NetTimeoutPopupResult>>();

		public bool isDisconnectPopupShowing;

		public NetTransportComponent transportComponent;

		public ZoneSession zoneSession;

		public uint? scenesvr_serial_start;

		public string ZoneName = "";

		public static MSDKLoginRet AccountInfo = new MSDKLoginRet();

		public static string OpenId = "";

		public bool IsAppPaused => isAppPaused;

		public bool IsPopNetError => isPopNetError;

		public uint SceneServerSerialOffset
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (uint)ExprUtility.Subtract(((int)scenesvr_serial_start.Value), (1));
					case 2:
						return (uint)(0);
					}
					num = (scenesvr_serial_start.HasValue ? 1 : 2);
				}
			}
		}

		public static EndpointConfig EPConfig
		{
			get
			{
				return NetTransportComponent.EPConfig;
			}
			set
			{
				NetTransportComponent.EPConfig = value;
			}
		}

		public static bool isOldNet
		{
			get
			{
				return NetTransportComponent.isOldNet;
			}
			set
			{
				NetTransportComponent.isOldNet = value;
			}
		}

		public static bool _fix_udpate
		{
			get
			{
				return NetTransportComponent._fix_udpate;
			}
			set
			{
				NetTransportComponent._fix_udpate = value;
			}
		}
	}
}
