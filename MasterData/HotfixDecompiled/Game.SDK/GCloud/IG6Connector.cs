namespace GCloud
{
	public interface IG6Connector
	{
		bool Connected { get; }

		event ResultEventHandler ConnectEvent;

		event ResultEventHandler DisconnectEvent;

		event ResultEventHandler RelayConnectEvent;

		event StateChangedEventHandler StateChangedEvent;

		event RecvedDataEventHandler RecvedDataEvent;

		ConnectorResult Initialize(G6ConnectorInitInfo initInfo);

		ConnectorResult Connect(string url, bool clearBuffer = true);

		ConnectorResult RelayConnect(bool force = false, bool clearBuffer = false);

		ConnectorResult Disconnect();

		bool CanRelayConnect();

		bool Write(G6ConnMessage msg);

		bool Read(ref G6ConnMessage msg);
	}
}
