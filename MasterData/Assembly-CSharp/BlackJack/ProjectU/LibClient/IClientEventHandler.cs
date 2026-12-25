namespace BlackJack.ProjectU.LibClient;

public interface IClientEventHandler
{
	void OnConnected();

	void OnDisconnected();

	void OnError(int p1, string p2 = null);

	void OnLoginByAuthTokenAck(int p1, bool p2, string p3);

	void OnLoginBySessionTokenAck(int p1);

	void OnMessage(object p1, int p2);
}
