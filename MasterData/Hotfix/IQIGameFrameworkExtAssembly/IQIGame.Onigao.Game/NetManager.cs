using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class NetManager : Singleton<NetManager>
{
	private struct Section : IComparable<Section>
	{
		public int MinId;

		public int MaxId;

		public int CompareTo(Section o)
		{
			if (MinId > o.MaxId)
			{
				return 1;
			}
			if (o.MinId <= MinId && MinId <= o.MaxId)
			{
				return 0;
			}
			return -1;
		}
	}

	private readonly SortedDictionary<Section, string> m_msgIdChannelNameMap = new SortedDictionary<Section, string>();

	private readonly ConcurrentDictionary<string, NetSession> m_sessions = new ConcurrentDictionary<string, NetSession>();

	private readonly Dictionary<string, int> m_channelHeartbeats = new Dictionary<string, int>();

	private NetManager()
	{
		FrameworkEntry.Network.NetworkClosedEventHandler += OnServerConnectionClosed;
		FrameworkEntry.Network.NetworkErrorEventHandler += OnNetWorkError;
	}

	public void CreateNetworkChannel(string channelName, int heartBeatInterval, int minMsgID, int maxMsgID)
	{
		m_channelHeartbeats.set_Item(channelName, heartBeatInterval);
		Section key = default;
		key.MaxId = maxMsgID;
		key.MinId = minMsgID;
		if (m_msgIdChannelNameMap.ContainsKey(key))
		{
			m_msgIdChannelNameMap.set_Item(key, channelName);
		}
		else
		{
			m_msgIdChannelNameMap.Add(key, channelName);
		}
		EnsureSession(channelName);
	}

	private NetSession EnsureSession(string channelName)
	{
		if (m_sessions.TryGetValue(channelName, out var value))
		{
			return value;
		}
		INetworkChannel networkChannel = FrameworkEntry.Network.GetNetworkChannel(channelName);
		if (networkChannel == null)
		{
			if (!m_channelHeartbeats.TryGetValue(channelName, out var value2))
			{
				throw new InvalidOperationException("Channel has not been registered: " + channelName);
			}
			networkChannel = FrameworkEntry.Network.CreateNetworkChannel(channelName, Singleton<NetworkChannelHelper>.Instance);
			networkChannel.HeartBeatInterval = value2;
		}
		value = new NetSession(networkChannel);
		m_sessions.set_Item(channelName, value);
		networkChannel.RegisterHandler(HandlePacket);
		return value;
	}

	private void HandlePacket(BasePacket basePacket, INetworkChannel channel, long generation)
	{
		ReceivePackage receivePackage = (ReceivePackage)basePacket;
		try
		{
			NetSession session = GetSession(channel.Name);
			if (session != null && session.OwnsChannel(channel))
			{
				session.ProcessReceivePackage(receivePackage, generation);
			}
			receivePackage.Active = false;
		}
		finally
		{
			ConcurrentClassPool<ReceivePackage>.Put(receivePackage);
		}
	}

	internal void SendHeartBeat(INetworkChannel channel)
	{
		if (m_sessions.TryGetValue(channel.Name, out var value))
		{
			value.SendHeartBeat();
		}
	}

	public (int, int) GetChannelMsgIdRange(string channelName)
	{
		foreach (KeyValuePair<Section, string> item in m_msgIdChannelNameMap)
		{
			if (item.Value.Equals(channelName))
			{
				return (item.Key.MinId, item.Key.MaxId);
			}
		}
		return (0, 0);
	}

	public async Task<NetSession> ConnectToChannel(string channelName, CNetHandler cNetHandler, INetSessionConnector sessionConnector, string host, int port)
	{
		NetSession session = EnsureSession(channelName);
		return (await session.Connect(cNetHandler, sessionConnector, host, port)) ? session : null;
	}

	private IPAddress GetServerIpAddress(string ip)
	{
		IPAddress[] hostAddresses = Dns.GetHostAddresses(ip);
		IPAddress iPAddress = null;
		if (hostAddresses != null && hostAddresses.Length != 0)
		{
			IPAddress[] array = hostAddresses;
			foreach (IPAddress iPAddress2 in array)
			{
				if (iPAddress2.AddressFamily == AddressFamily.InterNetwork)
				{
					return iPAddress2;
				}
			}
			return hostAddresses[0];
		}
		return IPAddress.Parse(ip);
	}

	internal Task<bool> ConnectToChannel(INetworkChannel channel, long generation, string host, int port)
	{
		if (string.IsNullOrEmpty(host))
		{
			Debug.LogError("host string is invalid.");
			return Task.FromResult(result: false);
		}
		IPAddress serverIpAddress = GetServerIpAddress(host);
		Debug.LogFormat($"start connect addressList {serverIpAddress}:{port}");
		return channel.Connect(generation, serverIpAddress, port, null);
	}

	public NetSession GetSession(string channelName)
	{
		m_sessions.TryGetValue(channelName, out var value);
		return value;
	}

	public List<NetSession> GetAllSession()
	{
		return new List<NetSession>(m_sessions.Values);
	}

	public void CloseAllSession()
	{
		foreach (KeyValuePair<string, NetSession> session in m_sessions)
		{
			session.Value.Close(active: true);
		}
	}

	public void DestoryAllSession()
	{
		foreach (string item in new List<string>(m_sessions.Keys))
		{
			DestroySession(item);
		}
	}

	public void DestroySession(string channelName)
	{
		FrameworkEntry.Network.DestroyNetworkChannel(channelName);
	}

	internal void ReleaseChannel(INetworkChannel channel)
	{
		if (m_sessions.TryGetValue(channel.Name, out var value) && value.OwnsChannel(channel))
		{
			m_sessions.TryRemove(channel.Name, out var _);
			value.Dispose();
		}
	}

	private void OnNetWorkError(INetworkChannel channel, long generation, NetworkErrorCode errorCode, SocketError socketError, string errorMessage, object userData)
	{
		NetSession session = GetSession(channel.Name);
		Singleton<ThreadHelper>.Instance.CallInMainThread(() =>
		{
			if (session != null && session.OwnsChannel(channel) && session.IsCurrentGeneration(generation))
			{
				Debug.LogWarningFormat("network channel = " + channel.Name + ": Network Error, msg = " + errorMessage);
				channel.Close(notify: true, generation);
			}
		});
	}

	private void OnServerConnectionClosed(INetworkChannel channel, long generation)
	{
		NetSession session = GetSession(channel.Name);
		Singleton<ThreadHelper>.Instance.CallInMainThread(async () =>
		{
			if (session == null || !session.OwnsChannel(channel))
			{
				return;
			}
			try
			{
				await session.HandleDisconnected(generation);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		});
	}
}
