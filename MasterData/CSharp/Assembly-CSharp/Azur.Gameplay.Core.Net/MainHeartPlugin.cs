using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Protocal.Cs;

namespace Azur.Gameplay.Core.Net;

public class MainHeartPlugin : NetPluginBase
{
	public float HeartReceiveLimit;

	public float HeartInterval;

	public int HeartMemberCount;

	private MainChannel m_MainChannel;

	private bool m_TimeLost;

	private bool m_BreakConnect;

	private ThreadSafeStopwatch m_Watch;

	private ThreadSafeStopwatch m_WatchLost;

	private long m_HeartSendTime;

	private const float HEART_SEND_BASE_NUMBER = 1000f;

	public override ENetPluginType PluginType => ENetPluginType.Heart;

	public MainHeartPlugin(float heartInterval = 3f, float heartReceiveLimit = 5f)
	{
		HeartInterval = heartInterval;
		HeartReceiveLimit = heartReceiveLimit;
	}

	public override void Initialize(IChannel channel)
	{
		base.Initialize(channel);
		m_MainChannel = Channel as MainChannel;
		m_TimeLost = false;
		if (m_MainChannel == null)
		{
			MJLog.LogError("MainHeartPlugin need MainChannel");
		}
		else
		{
			Channel.AddListener(503, OnReceiveHeart);
		}
	}

	private void RefreshHeartStream(INetMsg netMsg)
	{
		if (m_WatchLost != null && m_Watch != null)
		{
			if (m_MainChannel.GameConnectStatus != EGameConnectStatus.InGame)
			{
				m_WatchLost?.Stop();
				m_WatchLost?.Reset();
				m_Watch?.Stop();
				m_Watch?.Reset();
			}
			else if (netMsg != null && netMsg is NetMsgData { protoData: SCPing protoData })
			{
				CalPing(protoData);
				m_WatchLost?.Stop();
				m_WatchLost?.Restart();
			}
		}
	}

	private void SendHeartStream()
	{
		if (m_MainChannel.GameConnectStatus != EGameConnectStatus.InGame)
		{
			m_TimeLost = false;
			m_WatchLost?.Stop();
			m_Watch?.Stop();
			return;
		}
		if (m_MainChannel.GameConnectStatus == EGameConnectStatus.Reconnecting)
		{
			m_TimeLost = false;
		}
		if (m_Watch == null)
		{
			m_Watch = new ThreadSafeStopwatch();
			m_Watch.Start();
		}
		if (m_WatchLost == null)
		{
			m_WatchLost = new ThreadSafeStopwatch();
			m_WatchLost.Start();
		}
		if (m_Watch.ElapsedMilliseconds < m_HeartSendTime)
		{
			m_HeartSendTime = 0L;
			HeartMemberCount = 0;
		}
		if ((float)(m_WatchLost.ElapsedMilliseconds - m_Watch.ElapsedMilliseconds) >= HeartReceiveLimit * 1000f || (float)m_Watch.ElapsedMilliseconds > (HeartReceiveLimit + HeartInterval) * 1000f)
		{
			m_TimeLost = true;
			m_WatchLost.Stop();
			m_WatchLost.Reset();
			m_Watch.Stop();
			m_Watch.Reset();
		}
		else if ((float)m_Watch.ElapsedMilliseconds > HeartInterval * 1000f)
		{
			if (m_Watch.ElapsedMilliseconds < m_HeartSendTime)
			{
				HeartMemberCount = 0;
			}
			int num = (int)((float)m_Watch.ElapsedMilliseconds / (HeartInterval * 1000f));
			bool flag = false;
			if (num > HeartMemberCount)
			{
				HeartMemberCount = num;
				flag = true;
			}
			if (flag)
			{
				m_HeartSendTime = m_Watch.ElapsedMilliseconds;
				m_Watch.Restart();
				SendHeartMessage();
			}
		}
	}

	public override void Update()
	{
		base.Update();
		if (m_MainChannel.GameConnectStatus != EGameConnectStatus.InGame)
		{
			m_WatchLost?.Stop();
			m_Watch?.Stop();
			m_TimeLost = false;
			return;
		}
		if (m_MainChannel.GameConnectStatus == EGameConnectStatus.Reconnecting)
		{
			m_TimeLost = false;
		}
		if (m_TimeLost)
		{
			m_TimeLost = false;
			Channel.Disconnect(isBreak: true);
		}
		else if (!m_BreakConnect && m_Watch != null && !m_Watch.IsRunning)
		{
			m_Watch.Start();
		}
	}

	public override void OnConnectBreak()
	{
		base.OnConnectBreak();
		m_BreakConnect = true;
	}

	public override void OnConnected()
	{
		base.OnConnected();
		m_BreakConnect = false;
		if (m_Watch != null)
		{
			m_Watch.Reset();
			m_Watch.Restart();
		}
		if (m_WatchLost != null)
		{
			m_WatchLost.Stop();
			m_WatchLost.Reset();
			m_WatchLost.Restart();
		}
	}

	public override void AfterCreateSocket()
	{
		base.AfterCreateSocket();
		if (Channel.Socket != null)
		{
			BaseSocket socket = Channel.Socket;
			socket.receiveThreadHandler = (Action<INetMsg>)Delegate.Combine(socket.receiveThreadHandler, new Action<INetMsg>(RefreshHeartStream));
		}
		if (Channel.GetPlugin(ENetPluginType.Parallel) is ParallelTaskPlugin parallelTaskPlugin)
		{
			parallelTaskPlugin.parallelThreadHandler = (Action)Delegate.Combine(parallelTaskPlugin.parallelThreadHandler, new Action(SendHeartStream));
		}
	}

	public override void BeforeDisposeSocket()
	{
		base.BeforeDisposeSocket();
		if (Channel.Socket != null)
		{
			BaseSocket socket = Channel.Socket;
			socket.receiveThreadHandler = (Action<INetMsg>)Delegate.Remove(socket.receiveThreadHandler, new Action<INetMsg>(RefreshHeartStream));
		}
		if (Channel.GetPlugin(ENetPluginType.Parallel) is ParallelTaskPlugin parallelTaskPlugin)
		{
			parallelTaskPlugin.parallelThreadHandler = (Action)Delegate.Remove(parallelTaskPlugin.parallelThreadHandler, new Action(SendHeartStream));
		}
	}

	public override void Dispose()
	{
		base.Dispose();
		m_TimeLost = false;
		Channel.RemoveListener(503, OnReceiveHeart);
		if (m_WatchLost != null)
		{
			m_WatchLost.Stop();
			m_WatchLost = null;
		}
		if (m_Watch != null)
		{
			m_Watch.Stop();
			m_Watch = null;
		}
	}

	protected void SendHeartMessage()
	{
		NetMsgData netMsgData = NetMsgData.Get();
		CSPing cSPing = ProtoFactory.Get<CSPing>();
		cSPing.ping = (uint)MainHeartPingCache.GetInstance().GetLastPing();
		cSPing.clientTs = (ulong)DateTimeOffset.Now.ToUnixTimeMilliseconds();
		netMsgData.SetData(503, NetManager.PlayerID, cSPing, null, isMask: false);
		Channel.Socket?.SendMsg(netMsgData);
		_ = NetManager.IsOpenLog;
	}

	private void OnReceiveHeart(int errorCode, object data)
	{
		if (errorCode == 0)
		{
			SCPing sCPing = data as SCPing;
			TimeUtility.SyncServerTime(sCPing.time, sCPing.timeMsec, sCPing.timeZone);
		}
	}

	private void CalPing(SCPing ping)
	{
		long num = DateTimeOffset.Now.ToUnixTimeMilliseconds() - (long)ping.clientTs;
		if (num > 0)
		{
			MainHeartPingCache.GetInstance().Add((int)num);
		}
	}
}
