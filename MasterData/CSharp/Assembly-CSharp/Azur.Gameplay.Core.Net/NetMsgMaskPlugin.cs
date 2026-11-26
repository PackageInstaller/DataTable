using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Core.Net;

public class NetMsgMaskPlugin : NetPluginBase
{
	public float MaskTimeLimit;

	private float m_MaskTimer = -1f;

	private readonly List<ulong> m_MsgMaskCache = new List<ulong>(4);

	public override ENetPluginType PluginType => ENetPluginType.MsgMask;

	public NetMsgMaskPlugin(float maskTimeLimit = 10f)
	{
		MaskTimeLimit = maskTimeLimit;
	}

	public override void OnConnecting()
	{
		base.OnConnecting();
		NetManager.ShowNetMask("socket connecting");
	}

	public override void OnConnected()
	{
		base.OnConnected();
		NetManager.HideNetMask("socket connected");
	}

	public override void OnConnectFailure()
	{
		base.OnConnectFailure();
		NetManager.HideNetMask("socket connect failure");
	}

	public override void OnSendMsg(INetMsg msg)
	{
		base.OnSendMsg(msg);
		ShowNetMask(msg as NetMsgData);
	}

	public override void OnReceiveMsg(INetMsg msg)
	{
		base.OnReceiveMsg(msg);
		HideNetMask(msg as NetMsgData);
	}

	public override void OnConnectBreak()
	{
		base.OnConnectBreak();
		ClearMsgMaskCache();
	}

	public override void BeforeDisposeSocket()
	{
		base.BeforeDisposeSocket();
		ClearMsgMaskCache();
	}

	public override void Update()
	{
		base.Update();
		if (m_MsgMaskCache.Count > 0 && m_MaskTimer > 0f)
		{
			float num = Time.unscaledDeltaTime;
			if (num > MaskTimeLimit / 3f)
			{
				num = MaskTimeLimit / 10f;
			}
			m_MaskTimer -= num;
			if (m_MaskTimer <= 0f)
			{
				OnMaskTimeOut();
			}
		}
	}

	private void OnMaskTimeOut()
	{
		ClearMsgMaskCache();
		Channel.Disconnect(isBreak: true);
	}

	private void ClearMsgMaskCache()
	{
		if (m_MsgMaskCache.Count > 0)
		{
			NetManager.HideNetMask("ClearMsgMaskCache", m_MsgMaskCache.Count);
			m_MsgMaskCache.Clear();
		}
		m_MaskTimer = 0f;
	}

	private void ShowNetMask(NetMsgData msg)
	{
		if (msg == null || !msg.isMask)
		{
			return;
		}
		ulong messageKey = GetMessageKey(msg.msgId, msg.seqNo);
		if (!m_MsgMaskCache.Contains(messageKey))
		{
			m_MsgMaskCache.Add(messageKey);
			string log = null;
			if (NetManager.IsOpenLog)
			{
				log = $"msgId: {msg.msgId}, seqNO: {msg.seqNo}";
			}
			m_MaskTimer = MaskTimeLimit;
			NetManager.ShowNetMask(log);
		}
	}

	private void HideNetMask(NetMsgData msg)
	{
		if (msg == null)
		{
			return;
		}
		ulong messageKey = GetMessageKey(msg.msgId, msg.seqNo);
		string log = null;
		if (m_MsgMaskCache.Remove(messageKey))
		{
			if (NetManager.IsOpenLog)
			{
				log = $"msgId: {msg.msgId}, seqNO: {msg.seqNo}";
			}
			NetManager.HideNetMask(log);
		}
	}

	private static ulong GetMessageKey(int msgId, uint seqNO)
	{
		return (ulong)(((long)msgId << 32) + seqNO);
	}
}
