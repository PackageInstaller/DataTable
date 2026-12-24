namespace FrameSync.Network.General.Server
{
	public interface ISessionListener
	{
		void OnReceive(ISession session, NetMessage msg);

		void OnDisconnected(ISession session);
	}
}
