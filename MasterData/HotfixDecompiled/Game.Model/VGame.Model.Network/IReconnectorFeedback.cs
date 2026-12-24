namespace VGame.Model.Network
{
	public interface IReconnectorFeedback
	{
		void OnReconnectStarted(Reconnector reconnector);

		void OnReconnectStopped(Reconnector reconnector);

		void OnReconnectFailed(Reconnector reconnector, int errorCode);
	}
}
