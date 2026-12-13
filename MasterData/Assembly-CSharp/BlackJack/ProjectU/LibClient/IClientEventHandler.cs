namespace BlackJack.ProjectU.LibClient;

public interface IClientEventHandler
{
	void OnConnected();

	void OnDisconnected();

	void OnError(int _1, string _1 = null);

	void OnLoginByAuthTokenAck(int _1, bool _1, string _1);

	void OnLoginBySessionTokenAck(int _1);

	void OnMessage(object _1, int _1);
}
