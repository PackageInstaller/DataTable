using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Protocal.ProtoID;

namespace Azur.Gameplay.Core.Net;

public class NetMsgDispatcher
{
	private readonly Dictionary<CSProtoIDType, List<OnNetMsgCallback>> m_ArgsCallbacks;

	public NetMsgDispatcher()
	{
		m_ArgsCallbacks = new Dictionary<CSProtoIDType, List<OnNetMsgCallback>>();
	}

	public static NetMsgDispatcher Get()
	{
		CommonPool<NetMsgDispatcher>.CreateInstance();
		return CommonPool<NetMsgDispatcher>.Instance.Get();
	}

	public void Dispose()
	{
		foreach (KeyValuePair<CSProtoIDType, List<OnNetMsgCallback>> argsCallback in m_ArgsCallbacks)
		{
			foreach (OnNetMsgCallback item in argsCallback.Value)
			{
				NetManager.RemoveListener(argsCallback.Key, item);
			}
		}
		m_ArgsCallbacks.Clear();
		CommonPool<NetMsgDispatcher>.Instance.Recycle(this);
	}

	public void Listen(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		if (!m_ArgsCallbacks.TryGetValue(protoId, out var value))
		{
			value = new List<OnNetMsgCallback>();
			m_ArgsCallbacks.Add(protoId, value);
		}
		value.Add(callback);
		NetManager.AddListener(protoId, callback);
	}

	public void Cancel(CSProtoIDType protoId, OnNetMsgCallback callback)
	{
		if (m_ArgsCallbacks.TryGetValue(protoId, out var value))
		{
			value.Remove(callback);
		}
		NetManager.RemoveListener(protoId, callback);
	}
}
