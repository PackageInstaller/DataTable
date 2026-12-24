namespace FrameSync.Network.General.Server
{
	public interface IGateway
	{
		void Clean();

		void Dump();

		void Tick();
	}
}
