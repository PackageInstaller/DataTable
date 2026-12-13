using System;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ProjectU.LibClient;

namespace BlackJack.ProjectU.PlayerContext;

public class NetWorkClient : IPlayerContextNetworkClient
{
	private readonly IClient m_client;

	public NetWorkClient(IClient _1)
	{
		m_client = _1;
	}

	public bool LoginByAuthToken(string _1, int _1, string _1, string _1, string _1, string _1, int _1, int _1, string _1)
	{
		return m_client.LoginByAuthToken(_1, _1, _1, _1, _1, _1, _1, _1, _1);
	}

	public bool LoginBySessionToken(string _1, string _1, string _1, int _1, int _1, string _1)
	{
		return m_client.LoginBySessionToken(_1, _1, _1, _1, _1, _1);
	}

	public bool Disconnect()
	{
		return m_client.Disconnect();
	}

	public bool SendMessage(object _1)
	{
		return m_client.SendMessage(_1);
	}

	public void Tick()
	{
		m_client.Tick();
	}

	public void Close()
	{
		m_client.Close();
	}

	public void BlockProcessMsg(bool _1)
	{
		m_client.BlockProcessMsg(_1);
	}

	public void RegConnectionLogEvent(Action<string> _1)
	{
	}
}
