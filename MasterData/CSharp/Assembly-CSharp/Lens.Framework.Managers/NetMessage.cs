using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Protocal.ProtoID;

namespace Lens.Framework.Managers;

public class NetMessage : INetMsgDispatcher
{
	private Dictionary<int, List<OnNetMsgCallback>> m_pDic = new Dictionary<int, List<OnNetMsgCallback>>();

	private Dictionary<ulong, OnNetMsgCallback> m_pOnceDic = new Dictionary<ulong, OnNetMsgCallback>();

	private List<OnNetMsgReceiveDelegate> m_pListenAlls = new List<OnNetMsgReceiveDelegate>();

	private ulong GetMessageKey(int msgId, uint seqNo)
	{
		return (ulong)(((long)msgId << 32) + seqNo);
	}

	public void ClearOnceListeners()
	{
		Dictionary<ulong, OnNetMsgCallback> dictionary = new Dictionary<ulong, OnNetMsgCallback>();
		foreach (KeyValuePair<ulong, OnNetMsgCallback> item in m_pOnceDic)
		{
			dictionary.Add(item.Key, item.Value);
		}
		foreach (OnNetMsgCallback value in dictionary.Values)
		{
			value?.Invoke(ClientProtocal.ClientCallBackErrorCode, Array.Empty<byte>());
		}
		dictionary.Clear();
		m_pOnceDic.Clear();
	}

	public void ClearAll()
	{
		ClearOnceListeners();
		m_pDic.Clear();
		m_pListenAlls.Clear();
	}

	public void AddListener(int msgId, OnNetMsgCallback callback)
	{
		if (m_pDic.TryGetValue(msgId, out var value))
		{
			value.Add(callback);
			return;
		}
		value = new List<OnNetMsgCallback>();
		value.Add(callback);
		m_pDic.Add(msgId, value);
	}

	public void RemoveListener(int msgId, OnNetMsgCallback callback)
	{
		if (m_pDic.TryGetValue(msgId, out var value))
		{
			value.Remove(callback);
		}
	}

	public void AddListenerOnce(INetMsg msg, OnNetMsgCallback callback)
	{
		if (!(msg is NetMsgData { msgId: var msgId, seqNo: var seqNo }))
		{
			MJLog.LogError("msg is not NetMsgData", ELogModule.Net);
			return;
		}
		ulong messageKey = GetMessageKey(msgId, seqNo);
		m_pOnceDic.TryGetValue(messageKey, out var _);
		m_pOnceDic.set_Item(messageKey, callback);
	}

	public void RemoveListenerOnce(INetMsg msg)
	{
		if (msg is NetMsgData { msgId: var msgId, seqNo: var seqNo })
		{
			ulong messageKey = GetMessageKey(msgId, seqNo);
			if (m_pOnceDic.TryGetValue(messageKey, out var _))
			{
				m_pOnceDic.Remove(messageKey);
			}
		}
	}

	public void AddListenAll(OnNetMsgReceiveDelegate callback)
	{
		m_pListenAlls.Add(callback);
	}

	public void RemoveListenAll(OnNetMsgReceiveDelegate callback)
	{
		m_pListenAlls.Remove(callback);
	}

	public void ReceiveNetMsg(INetMsg msg)
	{
		if (!(msg is NetMsgData { msgId: var msgId, errorId: var errorId } netMsgData))
		{
			return;
		}
		_ = NetManager.IsOpenLog;
		uint seqNo = netMsgData.seqNo;
		ulong messageKey = GetMessageKey(msgId, seqNo);
		if (m_pOnceDic.Remove(messageKey, out var value))
		{
			try
			{
				value?.Invoke(errorId, netMsgData.protoData);
			}
			catch (Exception ex)
			{
				MJLog.LogError(ex.ToString());
			}
		}
		if (m_pDic.TryGetValue(msgId, out var value2))
		{
			for (int i = 0; i < value2.Count; i++)
			{
				try
				{
					value2.get_Item(i)(errorId, netMsgData.protoData);
				}
				catch (Exception ex2)
				{
					MJLog.LogError(ex2.ToString());
				}
			}
		}
		for (int j = 0; j < m_pListenAlls.Count; j++)
		{
			try
			{
				m_pListenAlls.get_Item(j)(netMsgData);
			}
			catch (Exception ex3)
			{
				MJLog.LogError(ex3.ToString());
			}
		}
		if (!NetConst.ErrorCodeTriggerWhiteMsg.Contains((CSProtoIDType)msgId))
		{
			NetManager.ShowErrorCodeTip(msgId, errorId);
		}
		NetMsgData.Return(netMsgData, RecycleProtoType.WhiteList);
	}
}
