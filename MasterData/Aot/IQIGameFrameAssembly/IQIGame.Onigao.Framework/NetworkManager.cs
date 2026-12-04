using System;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

[DisallowMultipleComponent]
public class NetworkManager : FrameMonoModule
{
	private Dictionary<string, NetworkChannel> m_NetworkChannels;

	private readonly object m_EventLock = new object();

	public event Action<INetworkChannel, long> NetworkClosedEventHandler;

	public event Action<INetworkChannel, int> NetworkMissHeartBeatEventHandler;

	public event Action<INetworkChannel, long, NetworkErrorCode, SocketError, string, object> NetworkErrorEventHandler;

	public event Action<INetworkChannel, object> NetworkCustomErrorEventHandler;

	protected override void OnInit()
	{
		m_NetworkChannels = new Dictionary<string, NetworkChannel>();
		NetworkClosedEventHandler = null;
		NetworkMissHeartBeatEventHandler = null;
		NetworkErrorEventHandler = null;
		NetworkCustomErrorEventHandler = null;
		FrameworkEntry.MonoDriver.updateEvent += OnUpdate;
	}

	private void OnUpdate(float deltaTime, float unScaledDeltaTime)
	{
		foreach (KeyValuePair<string, NetworkChannel> networkChannel in m_NetworkChannels)
		{
			networkChannel.Value.Update(deltaTime, unScaledDeltaTime);
		}
	}

	protected override void OnEnterGame()
	{
	}

	public bool HasNetworkChannel(string name)
	{
		return m_NetworkChannels.ContainsKey(name ?? string.Empty);
	}

	public INetworkChannel GetNetworkChannel(string name)
	{
		NetworkChannel value = null;
		if (m_NetworkChannels.TryGetValue(name ?? string.Empty, out value))
		{
			return value;
		}
		return null;
	}

	public INetworkChannel[] GetAllNetworkChannels()
	{
		int num = 0;
		INetworkChannel[] array = new INetworkChannel[m_NetworkChannels.Count];
		foreach (KeyValuePair<string, NetworkChannel> networkChannel in m_NetworkChannels)
		{
			array[num++] = networkChannel.Value;
		}
		return array;
	}

	public void GetAllNetworkChannels(List<INetworkChannel> results)
	{
		if (results == null)
		{
			throw new FrameworkException("Results is invalid.");
		}
		results.Clear();
		foreach (KeyValuePair<string, NetworkChannel> networkChannel in m_NetworkChannels)
		{
			results.Add(networkChannel.Value);
		}
	}

	public INetworkChannel CreateNetworkChannel(string name, INetworkChannelHelper networkChannelHelper)
	{
		if (networkChannelHelper == null)
		{
			throw new FrameworkException("Network channel helper is invalid.");
		}
		if (networkChannelHelper.PacketHeaderLength < 0)
		{
			throw new FrameworkException("Packet header length is invalid.");
		}
		if (HasNetworkChannel(name))
		{
			throw new FrameworkException($"Already exist network channel '{name ?? string.Empty}'.");
		}
		NetworkChannel networkChannel = new NetworkChannel(name, networkChannelHelper);
		networkChannel.NetworkChannelClosed += OnNetworkChannelClosed;
		networkChannel.NetworkChannelMissHeartBeat += OnNetworkChannelMissHeartBeat;
		networkChannel.NetworkChannelError += OnNetworkChannelError;
		networkChannel.NetworkChannelCustomError += OnNetworkChannelCustomError;
		m_NetworkChannels.Add(name, networkChannel);
		return networkChannel;
	}

	public bool DestroyNetworkChannel(string name)
	{
		NetworkChannel value = null;
		if (m_NetworkChannels.TryGetValue(name ?? string.Empty, out value))
		{
			value.NetworkChannelClosed -= OnNetworkChannelClosed;
			value.NetworkChannelMissHeartBeat -= OnNetworkChannelMissHeartBeat;
			value.NetworkChannelError -= OnNetworkChannelError;
			value.NetworkChannelCustomError -= OnNetworkChannelCustomError;
			m_NetworkChannels.Remove(name);
			value.Shutdown();
			return true;
		}
		return false;
	}

	private void OnNetworkChannelClosed(NetworkChannel networkChannel, long generation)
	{
		if (NetworkClosedEventHandler != null)
		{
			lock (m_EventLock)
			{
				NetworkClosedEventHandler(networkChannel, generation);
			}
		}
	}

	private void OnNetworkChannelMissHeartBeat(NetworkChannel networkChannel, int missHeartBeatCount)
	{
		if (NetworkMissHeartBeatEventHandler != null)
		{
			lock (m_EventLock)
			{
				NetworkMissHeartBeatEventHandler(networkChannel, missHeartBeatCount);
			}
		}
	}

	private void OnNetworkChannelError(NetworkChannel networkChannel, long generation, NetworkErrorCode errorCode, SocketError socketErrorCode, string errorMessage, object userData)
	{
		if (NetworkErrorEventHandler != null)
		{
			lock (m_EventLock)
			{
				NetworkErrorEventHandler(networkChannel, generation, errorCode, socketErrorCode, errorMessage, userData);
			}
		}
	}

	private void OnNetworkChannelCustomError(NetworkChannel networkChannel, object customErrorData)
	{
		if (NetworkCustomErrorEventHandler != null)
		{
			lock (m_EventLock)
			{
				NetworkCustomErrorEventHandler(networkChannel, customErrorData);
			}
		}
	}

	protected override void OnShutdown()
	{
		if (m_NetworkChannels == null)
		{
			return;
		}
		foreach (KeyValuePair<string, NetworkChannel> item in new Dictionary<string, NetworkChannel>(m_NetworkChannels))
		{
			item.Value.Dispose();
		}
		m_NetworkChannels.Clear();
		NetworkClosedEventHandler = null;
		NetworkMissHeartBeatEventHandler = null;
		NetworkErrorEventHandler = null;
		NetworkCustomErrorEventHandler = null;
	}
}
