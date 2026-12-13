using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ProjectU.LibClient;

namespace BlackJack.ProjectU.PlayerContext;

public class ProjectUPlayerContextWrapper : IClientEventHandler
{
	private readonly IPlayerContextNetworkEventHandler m_playerContext;

	public ProjectUPlayerContextWrapper(IPlayerContextNetworkEventHandler _1)
	{
		m_playerContext = _1;
	}

	public void OnConnected()
	{
		m_playerContext.OnGameServerConnected();
	}

	public void OnDisconnected()
	{
		m_playerContext.OnGameServerDisconnected();
	}

	public void OnError(int _1, string _1 = null)
	{
		m_playerContext.OnGameServerError(_1, _1);
	}

	public void OnLoginByAuthTokenAck(int _1, bool _1, string _1)
	{
		m_playerContext.OnLoginByAuthTokenAck(_1, _1, _1);
	}

	public void OnLoginBySessionTokenAck(int _1)
	{
		m_playerContext.OnLoginBySessionTokenAck(_1);
	}

	public void OnMessage(object _1, int _1)
	{
		m_playerContext.OnGameServerMessage(_1, _1);
	}
}
