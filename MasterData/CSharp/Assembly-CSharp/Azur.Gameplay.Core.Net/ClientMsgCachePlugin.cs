using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Core.Net;

public class ClientMsgCachePlugin : NetPluginBase
{
	private readonly List<NetMsgData> m_ClientMsgCacheList = new List<NetMsgData>();

	private readonly List<NetMsgData> m_ResendList = new List<NetMsgData>();

	public override ENetPluginType PluginType => ENetPluginType.ClientCache;

	public void AddCache(NetMsgData data)
	{
		_ = Macro.log;
		m_ClientMsgCacheList.Add(data);
	}

	public int ReSendMsg()
	{
		int count = m_ClientMsgCacheList.Count;
		for (int i = 0; i < m_ClientMsgCacheList.Count; i++)
		{
			m_ResendList.Add(m_ClientMsgCacheList.get_Item(i));
		}
		m_ClientMsgCacheList.Clear();
		for (int j = 0; j < m_ResendList.Count; j++)
		{
			Channel?.Send(m_ResendList.get_Item(j));
		}
		return count;
	}

	public void RemoveCache(NetMsgData data)
	{
		bool flag = false;
		for (int i = 0; i < m_ClientMsgCacheList.Count; i++)
		{
			NetMsgData netMsgData = m_ClientMsgCacheList.get_Item(i);
			if (netMsgData.msgId == data.msgId && netMsgData.seqNo == data.seqNo)
			{
				m_ClientMsgCacheList.RemoveAt(i);
				NetMsgData.Return(netMsgData);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_ = data.seqNo;
		}
	}

	public bool CheckOutCache(NetMsgData data)
	{
		return m_ClientMsgCacheList.Contains(data);
	}

	public override void Dispose()
	{
		base.Dispose();
		m_ClientMsgCacheList.Clear();
	}
}
