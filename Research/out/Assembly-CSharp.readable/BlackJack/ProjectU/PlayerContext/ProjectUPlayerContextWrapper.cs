using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ProjectU.LibClient;

namespace BlackJack.ProjectU.PlayerContext;

public class ProjectUPlayerContextWrapper : IClientEventHandler
{
	private readonly IPlayerContextNetworkEventHandler m_playerContext;

	public ProjectUPlayerContextWrapper(IPlayerContextNetworkEventHandler p1)
	{
		m_playerContext = p1;
	}

	public void OnConnected()
	{
		m_playerContext.OnGameServerConnected();
	}

	public void OnDisconnected()
	{
		m_playerContext.OnGameServerDisconnected();
	}

	public void OnError(int p1, string p2 = null)
	{
		m_playerContext.OnGameServerError(p1, p2);
	}

	public void OnLoginByAuthTokenAck(int p1, bool p2, string p3)
	{
		m_playerContext.OnLoginByAuthTokenAck(p1, p2, p3);
	}

	public void OnLoginBySessionTokenAck(int p1)
	{
		m_playerContext.OnLoginBySessionTokenAck(p1);
	}

	public void OnMessage(object p1, int p2)
	{
		m_playerContext.OnGameServerMessage(p1, p2);
	}
}
