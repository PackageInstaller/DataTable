namespace BlackJack.BJFramework.Runtime.PlayerContext;

public interface IPlayerContextNetworkEventHandler
{
	void OnGameServerConnected();

	void OnGameServerDisconnected();

	void OnGameServerError(int _1, string _1 = null);

	void OnLoginByAuthTokenAck(int _1, bool _1, string _1);

	void OnLoginBySessionTokenAck(int _1);

	void OnGameServerMessage(object _1, int _1);
}
