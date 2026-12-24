namespace GCloud
{
	public interface IConnector
	{
		bool Connected { get; }

		event ResultEventHandler ConnectEvent;

		event ResultEventHandler DisconnectEvent;

		event ResultEventHandler RelayConnectEvent;

		event RecvedDataEventHandler RecvedDataEvent;

		event RecvedUDPDataEventHandler RecvedUDPDataEvent;

		event RouteChangedEventHandler RouteChangedEvent;

		event StateChangedEventHandler StateChangedEvent;

		event PingEventHandler PingEvent;

		ConnectorResult Initialize(ConnectorInitInfo initInfo);

		ConnectorResult Connect(int channel, string url, bool clearBuffer = true);

		ConnectorResult Connect(int channel, List<string> srvUrls, bool clearBuffer = true);

		ConnectorResult RelayConnect();

		ConnectorResult Disconnect();

		bool Write(byte[] data, int dataLen);

		bool WriteRoute(byte[] data, int dataLen, RouteInfoBase routeInfo);

		bool Read(ref byte[] buffer, ref int dataLength);

		bool WriteUDP(byte[] data, int dataLen, uint flags = 0u);

		bool ReadUDP(ref byte[] buffer, ref int dataLen);

		int SendPing();

		void SetAuthInfo(AuthType type, int channel, string appid, string openid, string token, string extInfo = "");

		void SetProtocolVersion(int headVersion, int bodyVersion);

		void SetClientType(ClientType type);

		void SetSockLinger(int linger);

		void SetRouteInfo(RouteInfoBase routeInfo);

		void SetSyncInfo(uint reserve, byte[] data, int len);

		bool GetConnectedInfo(ref ConnectedInfo info);
	}
}
