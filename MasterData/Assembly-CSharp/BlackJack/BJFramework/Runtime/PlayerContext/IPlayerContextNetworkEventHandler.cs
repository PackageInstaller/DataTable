namespace BlackJack.BJFramework.Runtime.PlayerContext;

public interface IPlayerContextNetworkEventHandler
{
	void OnGameServerConnected();

	void OnGameServerDisconnected();

	void OnGameServerError(int p1, string p2 = null);

	void OnLoginByAuthTokenAck(int p1, bool p2, string p3);

	void OnLoginBySessionTokenAck(int p1);

	void OnGameServerMessage(object p1, int p2);
}
