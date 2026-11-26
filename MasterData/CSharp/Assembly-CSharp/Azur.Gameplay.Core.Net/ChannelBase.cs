using System;
using System.Collections.Generic;
using Lens.Framework.Managers;

namespace Azur.Gameplay.Core.Net;

public abstract class ChannelBase : IChannel
{
	protected static readonly byte[] s_DefaultBytes = Array.Empty<byte>();

	protected Action m_ConnectedCallback;

	protected Action m_ConnectFailureCallback;

	protected INetMsgDispatcher m_MsgDispatcher;

	protected readonly Dictionary<ENetPluginType, NetPluginBase> m_Plugins = new Dictionary<ENetPluginType, NetPluginBase>();

	public abstract string Name { get; }

	public BaseSocket Socket { get; protected set; }

	public virtual bool Connected => Socket?.IsConnect ?? false;

	public int SocketConnectTimeOut { get; protected set; } = 10000;

	public abstract void Initialize(object param = null);

	public virtual void Connect(string ipOrHost, int port, Action sucCallback = null, Action failedCallback = null)
	{
		DisposeSocket();
		m_ConnectedCallback = sucCallback;
		m_ConnectFailureCallback = failedCallback;
		Socket = CreateSocket(ipOrHost, port);
		BaseSocket socket = Socket;
		socket.connectingHandler = (Action)Delegate.Combine(socket.connectingHandler, new Action(OnConnecting));
		BaseSocket socket2 = Socket;
		socket2.connectedHandler = (Action)Delegate.Combine(socket2.connectedHandler, new Action(OnConnected));
		BaseSocket socket3 = Socket;
		socket3.connectFailureHandler = (Action)Delegate.Combine(socket3.connectFailureHandler, new Action(OnConnectFailure));
		BaseSocket socket4 = Socket;
		socket4.sendFailureHandler = (Action)Delegate.Combine(socket4.sendFailureHandler, new Action(OnConnectBreak));
		BaseSocket socket5 = Socket;
		socket5.receiveFailureHandler = (Action)Delegate.Combine(socket5.receiveFailureHandler, new Action(OnConnectBreak));
		BaseSocket socket6 = Socket;
		socket6.receiveHandler = (Action<INetMsg>)Delegate.Combine(socket6.receiveHandler, new Action<INetMsg>(OnReceiveMsg));
		PluginsDoAfterCreateSocket();
		Socket.Connect(SocketConnectTimeOut);
	}

	public virtual void Disconnect(bool isBreak = false)
	{
		if (Socket != null && Socket.HasSocket)
		{
			Socket.Disconnect();
			if (isBreak)
			{
				OnConnectBreak();
			}
		}
	}

	public virtual void Reconnect()
	{
		if (Socket != null)
		{
			Disconnect();
			Socket.Connect();
		}
	}

	public virtual void DisposeSocket()
	{
		if (Socket != null)
		{
			PluginsDoBeforeDisposeSocket();
			Socket.Dispose();
			Socket = null;
		}
	}

	public virtual void Send(INetMsg msg)
	{
		OnSendMsg(msg);
		Socket?.SendMsg(msg);
	}

	public virtual void OnUpdate()
	{
		Socket?.Update();
		PluginsDoUpdate();
	}

	protected abstract BaseSocket CreateSocket(string ipOrHost, int port);

	protected virtual void OnConnecting()
	{
		PluginsDoConnecting();
	}

	protected virtual void OnConnected()
	{
		PluginsDoConnected();
		if (m_ConnectedCallback != null)
		{
			m_ConnectedCallback();
			m_ConnectedCallback = null;
			m_ConnectFailureCallback = null;
		}
	}

	protected virtual void OnConnectFailure()
	{
		PluginsDoConnectFailure();
		if (m_ConnectFailureCallback != null)
		{
			m_ConnectFailureCallback();
			m_ConnectFailureCallback = null;
			m_ConnectedCallback = null;
		}
	}

	protected virtual void OnConnectBreak()
	{
		PluginsDoConnectBreak();
	}

	protected virtual void OnSendMsg(INetMsg msg)
	{
		PluginsDoOnSendMsg(msg);
	}

	protected virtual void OnReceiveMsg(INetMsg msg)
	{
		PluginsDoOnReceiveMsg(msg);
		m_MsgDispatcher?.ReceiveNetMsg(msg);
	}

	public virtual void Dispose()
	{
		ClearAllPlugins();
		m_Plugins.Clear();
		DisposeSocket();
	}

	public virtual void AddListenAll(OnNetMsgReceiveDelegate callback)
	{
		m_MsgDispatcher?.AddListenAll(callback);
	}

	public virtual void RemoveListenAll(OnNetMsgReceiveDelegate callback)
	{
		m_MsgDispatcher?.RemoveListenAll(callback);
	}

	public virtual void AddListener(int msgId, OnNetMsgCallback callback)
	{
		m_MsgDispatcher?.AddListener(msgId, callback);
	}

	public virtual void RemoveListener(int msgId, OnNetMsgCallback callback)
	{
		m_MsgDispatcher?.RemoveListener(msgId, callback);
	}

	public virtual void AddPlugin(NetPluginBase plugin)
	{
		m_Plugins.Add(plugin.PluginType, plugin);
		plugin.Initialize(this);
	}

	public virtual NetPluginBase GetPlugin(ENetPluginType type)
	{
		return m_Plugins.GetValueOrDefault(type);
	}

	public virtual T GetPlugin<T>(ENetPluginType type) where T : NetPluginBase
	{
		return m_Plugins.GetValueOrDefault(type) as T;
	}

	protected void PluginsDoConnecting()
	{
		foreach (KeyValuePair<ENetPluginType, NetPluginBase> plugin in m_Plugins)
		{
			plugin.Value.OnConnecting();
		}
	}

	protected void PluginsDoConnected()
	{
		foreach (KeyValuePair<ENetPluginType, NetPluginBase> plugin in m_Plugins)
		{
			plugin.Value.OnConnected();
		}
	}

	protected void PluginsDoConnectFailure()
	{
		foreach (KeyValuePair<ENetPluginType, NetPluginBase> plugin in m_Plugins)
		{
			plugin.Value.OnConnectFailure();
		}
	}

	protected void PluginsDoConnectBreak()
	{
		foreach (KeyValuePair<ENetPluginType, NetPluginBase> plugin in m_Plugins)
		{
			plugin.Value.OnConnectBreak();
		}
	}

	protected void PluginsDoUpdate()
	{
		foreach (KeyValuePair<ENetPluginType, NetPluginBase> plugin in m_Plugins)
		{
			plugin.Value.Update();
		}
	}

	protected void PluginsDoAfterCreateSocket()
	{
		foreach (KeyValuePair<ENetPluginType, NetPluginBase> plugin in m_Plugins)
		{
			plugin.Value.AfterCreateSocket();
		}
	}

	protected void PluginsDoBeforeDisposeSocket()
	{
		foreach (KeyValuePair<ENetPluginType, NetPluginBase> plugin in m_Plugins)
		{
			plugin.Value.BeforeDisposeSocket();
		}
	}

	protected virtual void PluginsDoOnSendMsg(INetMsg msg)
	{
		foreach (KeyValuePair<ENetPluginType, NetPluginBase> plugin in m_Plugins)
		{
			plugin.Value.OnSendMsg(msg);
		}
	}

	protected virtual void PluginsDoOnReceiveMsg(INetMsg msg)
	{
		foreach (KeyValuePair<ENetPluginType, NetPluginBase> plugin in m_Plugins)
		{
			plugin.Value.OnReceiveMsg(msg);
		}
	}

	protected void ClearAllPlugins()
	{
		foreach (KeyValuePair<ENetPluginType, NetPluginBase> plugin in m_Plugins)
		{
			plugin.Value.Dispose();
		}
		m_Plugins.Clear();
	}
}
