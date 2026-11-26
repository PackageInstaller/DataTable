namespace Azur.Gameplay.Core.Net;

public abstract class ReconnectPluginBase : NetPluginBase
{
	protected readonly int AutoResendCount = 2;

	protected int m_CurCount;

	protected bool m_Reconnecting;

	public override ENetPluginType PluginType => ENetPluginType.Reconnect;

	public override void Initialize(IChannel channel)
	{
		base.Initialize(channel);
		m_Reconnecting = false;
	}

	public override void Dispose()
	{
		base.Dispose();
		m_Reconnecting = false;
		m_CurCount = 0;
	}

	public override void OnConnected()
	{
		base.OnConnected();
		if (m_Reconnecting)
		{
			OnReconnectSuccess();
		}
	}

	public override void OnConnectFailure()
	{
		base.OnConnectFailure();
		if (m_Reconnecting)
		{
			OnReconnectFailure();
		}
	}

	protected virtual void OnReconnectSuccess()
	{
		m_Reconnecting = false;
		m_CurCount = 0;
	}

	protected virtual void OnReconnectFailure()
	{
		m_Reconnecting = false;
		m_CurCount = 0;
	}

	public override void OnConnectBreak()
	{
		if (!m_Reconnecting)
		{
			ToReconnect();
		}
	}

	protected virtual void ToReconnect()
	{
		if (!m_Reconnecting)
		{
			if (m_CurCount >= 0 && m_CurCount < AutoResendCount)
			{
				m_CurCount++;
				m_Reconnecting = true;
				Channel.Reconnect();
			}
			else
			{
				m_Reconnecting = false;
				m_CurCount = 0;
				OnReconnectFailure();
			}
		}
	}
}
