using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using ProtoBuf;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.Service.Middleware;

public class ServiceMiddleware
{
	private EServerType m_Type;

	private readonly Dictionary<CSProtoIDType, List<OnNetMsgCallback>> m_Msg2ListenDic = new Dictionary<CSProtoIDType, List<OnNetMsgCallback>>();

	private NetMsgDispatcher m_NetMsgDispatcher;

	public Action<CSProtoIDType, OnNetMsgCallback> NetRegister { get; private set; }

	public ServiceMiddleware(EServerType type)
	{
		m_NetMsgDispatcher = NetMsgDispatcher.Get();
		NetRegister = m_NetMsgDispatcher.Listen;
		m_Type = type;
		if (type != EServerType.Server && type != EServerType.None)
		{
			EventAdapter<EServiceEvent>.instance.Listen(EServiceEvent.S2CMsg, OnReceiveS2CMsg);
			EventAdapter<EServiceEvent>.instance.Listen(EServiceEvent.C2SCallbackMsg, OnReceiveC2SCallbackMsg);
		}
	}

	public void OnDispose()
	{
		EventAdapter<EServiceEvent>.instance.Cancel(EServiceEvent.S2CMsg, OnReceiveS2CMsg);
		EventAdapter<EServiceEvent>.instance.Cancel(EServiceEvent.C2SCallbackMsg, OnReceiveC2SCallbackMsg);
		m_NetMsgDispatcher.Dispose();
		m_NetMsgDispatcher = null;
		NetRegister = null;
		m_Msg2ListenDic.Clear();
		m_Type = EServerType.None;
	}

	public void AddListener(CSProtoIDType protoId, OnNetMsgCallback call)
	{
		if (m_Type == EServerType.DungeonSimulator)
		{
			InnerAddListener(protoId, call);
		}
		else
		{
			m_NetMsgDispatcher.Listen(protoId, call);
		}
	}

	public void RemoveListener(CSProtoIDType protoId, OnNetMsgCallback call)
	{
		if (m_Type == EServerType.DungeonSimulator)
		{
			InnerRemoveListener(protoId, call);
		}
		else
		{
			m_NetMsgDispatcher.Cancel(protoId, call);
		}
	}

	public void SendMessage(CSProtoIDType protoId, IExtensible data = null, OnNetMsgCallback callback = null, bool isMask = true, NetChannel channel = NetChannel.Main)
	{
		if (m_Type == EServerType.DungeonSimulator)
		{
			NetMsgData netMsgData = NetMsgData.Get();
			netMsgData.SetData((ushort)protoId, 0u, data, callback, isMask);
			EventAdapter<EServiceEvent>.instance.Dispatch(EServiceEvent.C2SMsg, VarList.Get() < netMsgData);
		}
		else
		{
			NetManager.SendMessage(protoId, data, callback, isMask, channel);
		}
	}

	private void InnerAddListener(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		if (m_Msg2ListenDic.TryGetValue(protoId, out var value))
		{
			value.Add(callback);
			return;
		}
		value = new List<OnNetMsgCallback>();
		value.Add(callback);
		m_Msg2ListenDic.Add(protoId, value);
	}

	private void InnerRemoveListener(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		if (!m_Msg2ListenDic.TryGetValue(protoId, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			if (value.get_Item(num) == callback)
			{
				value.RemoveAt(num);
			}
		}
		if (value.Count == 0)
		{
			m_Msg2ListenDic.Remove(protoId);
		}
	}

	private void OnReceiveS2CMsg(EServiceEvent id, VarList args)
	{
		if (!(args.GetObject(0) is NetMsgData netMsgData))
		{
			return;
		}
		CSProtoIDType msgId = (CSProtoIDType)netMsgData.msgId;
		ushort errorId = netMsgData.errorId;
		if (!m_Msg2ListenDic.TryGetValue(msgId, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			try
			{
				value.get_Item(i)(errorId, netMsgData.protoData);
			}
			catch (Exception ex)
			{
				MJLog.LogError(ex.ToString());
			}
		}
	}

	private void OnReceiveC2SCallbackMsg(EServiceEvent id, VarList args)
	{
		NetMsgData netMsgData = args.GetObject(0) as NetMsgData;
		IExtensible msgData = args.GetObject(1) as IExtensible;
		if (netMsgData != null && netMsgData.callback != null)
		{
			netMsgData.callback(0, msgData);
		}
	}
}
