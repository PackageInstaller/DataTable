namespace FrameSync.Network.General.Client
{
	public interface IConnection
	{
		Signal<NetMessage> onReceive { get; }

		Signal<IConnection, int, string> onServerError { get; }

		uint Id { get; }

		bool IsActived { get; }

		ushort Ping { get; set; }

		IPEndPoint LocalEndPoint { get; }

		IPEndPoint RemoteEndPoint { get; }

		void Clean();

		void Close();

		void Connect(string remoteIP, int remotePort);

		void Connect(IPEndPoint[] listRemoteEndPoints);

		bool Send(NetMessage msg);

		void Tick();
	}
}
