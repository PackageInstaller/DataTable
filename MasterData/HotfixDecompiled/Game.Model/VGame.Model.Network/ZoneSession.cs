namespace VGame.Model.Network
{
	public class ZoneSession : Entity, IAwake
	{
		public NetworkComponent networkManager;

		public float _beginTime;

		public float _lastBeatTime;

		public float _BeatInterval = -954085569;

		public bool _islogin;

		public bool _isReconnectedCheckStart;

		public bool _forceBeat;

		public bool _heartbeatInFlight;

		private ZoneHeartBeatReq _beatReq;

		public GCloudConnection zoneConn;

		public int _DisConnectError;

		public int _ServerPushError;

		public bool _ShowReconnectTip = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public Reconnector _reconnector;

		public bool isRecovering;

		public List<ETTask<bool>> recoveryWaiters = new List<ETTask<bool>>();

		public int uniqid;

		private static string _channel;

		private bool isCDNTips;

		public OnZoneDisConnect ZoneDisConnectHandler { get; set; }

		public bool isLogin
		{
			get
			{
				return _islogin;
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						_islogin = value;
						if (value)
						{
							break;
						}
						return;
					case 1:
						_lastBeatTime = ET.Game.realtimeSinceStartup - _BeatInterval;
						return;
					}
					num = 1;
				}
			}
		}

		public ZoneHeartBeatReq beatReq
		{
			get
			{
								goto __obf_state_1248_default;
				__obf_state_1248_default:
					if (_beatReq == null)
					{
						goto __obf_state_1248_0;
					}
					goto IL_001a;
				__obf_state_1248_0:
					_beatReq = new ZoneHeartBeatReq();
					((ZoneHeartBeatReq)(_beatReq)).ClientVersion = (ClientVersionMsg)(new ClientVersionMsg());
					((ClientVersionMsg)(((ZoneHeartBeatReq)(_beatReq)).ClientVersion)).AppVersion = (VersionUtil.toSimpleVersion((string)(VersionManager.AppVersion)));
					((ClientVersionMsg)(((ZoneHeartBeatReq)(_beatReq)).ClientVersion)).ResVersion = (VersionUtil.toSimpleVersion((string)(((VersionManager)(VersionManager.Instance)).ResVersion)));
					((ClientVersionMsg)(((ZoneHeartBeatReq)(_beatReq)).ClientVersion)).ApkVersion = (VersionUtil.toSimpleVersion((string)(VersionPath.ApkVersion)));
					goto IL_001a;
				__obf_state_1248_2:
					{
						return _beatReq;
					}
				IL_001a:
					goto __obf_state_1248_2;


			}
		}

		public ServerTimeClock ServerTimeClock { get; } = new ServerTimeClock();

		public GCloudConnection ZoneConn => zoneConn;

		public long ConnectionVersion
		{
			get
			{
				int num = 0;
				GCloudConnection gCloudConnection = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ExprUtility.Multiply((-1691519837), (0));
					case 1:
						return ((GCloudConnection)(gCloudConnection)).ConnectionVersion;
					}
					GCloudConnection gCloudConnection2 = zoneConn;
					if (gCloudConnection2 == null)
					{
						gCloudConnection = gCloudConnection2;
						num = 2;
					}
					else
					{
						gCloudConnection = gCloudConnection2;
						num = 1;
					}
				}
			}
		}

		public long PendingLoginVersion { get; set; }

		public ETCancellationToken PendingRegistration { get; set; }

		public int ServerPushError
		{
			get
			{
				return _ServerPushError;
			}
			set
			{
				_ServerPushError = value;
			}
		}

		public bool IsConnOK
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (byte)(0) != 0;
					case 0:
						return ((GCloudConnection)(zoneConn)).IsConnected;
					}
					num = ((zoneConn != null) ? 0 : 1);
				}
			}
		}

		public int ConnState => 0;

		public bool ShowReconnectTip
		{
			get
			{
				return _ShowReconnectTip;
			}
			set
			{
				_ShowReconnectTip = value;
			}
		}

		public int LoginType { get; set; } = -1;

		public static string Channel
		{
			get
			{
				if (_channel == null)
				{
					switch (0)
					{
					}
					_channel = MSDKTools.GetConfigChannel().Trim((char)(0));
				}
				return _channel;
			}
		}

		public bool ClearToken { get; set; }
	}
}
