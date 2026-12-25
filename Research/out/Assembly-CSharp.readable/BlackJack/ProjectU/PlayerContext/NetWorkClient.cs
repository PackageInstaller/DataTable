using System;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ProjectU.LibClient;

namespace BlackJack.ProjectU.PlayerContext;

public class NetWorkClient : IPlayerContextNetworkClient
{
	private readonly IClient m_client;

	public NetWorkClient(IClient p1)
	{
		m_client = p1;
	}

	public bool LoginByAuthToken(string p1, int p2, string p3, string p4, string p5, string p6, int p7, int p8, string p9)
	{
		return m_client.LoginByAuthToken(p1, p2, p3, p4, p5, p6, p7, p8, p9);
	}

	public bool LoginBySessionToken(string p1, string p2, string p3, int p4, int p5, string p6)
	{
		return m_client.LoginBySessionToken(p1, p2, p3, p4, p5, p6);
	}

	public bool Disconnect()
	{
		return m_client.Disconnect();
	}

	public bool SendMessage(object p1)
	{
		return m_client.SendMessage(p1);
	}

	public void Tick()
	{
		m_client.Tick();
	}

	public void Close()
	{
		m_client.Close();
	}

	public void BlockProcessMsg(bool p1)
	{
		m_client.BlockProcessMsg(p1);
	}

	public void RegConnectionLogEvent(Action<string> p1)
	{
	}
}
