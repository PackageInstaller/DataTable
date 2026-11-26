namespace Azur.Gameplay.Core.Net;

public abstract class NetPluginBase
{
	public IChannel Channel { get; private set; }

	public abstract ENetPluginType PluginType { get; }

	public virtual void Initialize(IChannel channel)
	{
		Channel = channel;
	}

	public virtual void OnConnecting()
	{
	}

	public virtual void OnConnected()
	{
	}

	public virtual void OnConnectFailure()
	{
	}

	public virtual void OnConnectBreak()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void AfterCreateSocket()
	{
	}

	public virtual void BeforeDisposeSocket()
	{
	}

	public virtual void OnSendMsg(INetMsg msg)
	{
	}

	public virtual void OnReceiveMsg(INetMsg msg)
	{
	}

	public virtual void Dispose()
	{
	}
}
