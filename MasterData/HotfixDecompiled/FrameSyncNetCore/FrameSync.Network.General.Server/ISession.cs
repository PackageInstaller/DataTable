namespace FrameSync.Network.General.Server
{
	public interface ISession
	{
		uint AuthToken { get; set; }

		uint Id { get; }

		bool IsActived { get; }

		ushort Ping { get; set; }

		IPEndPoint LocalEndPoint { get; }

		IPEndPoint RemoteEndPoint { get; }

		bool Send(NetMessage msg);

		void Tick(int currentMS);
	}
}
