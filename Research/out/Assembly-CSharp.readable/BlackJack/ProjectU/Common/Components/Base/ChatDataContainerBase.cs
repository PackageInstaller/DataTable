using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ChatDataContainerBase : IChatDataContainerBase
{
	private ChatDataSectionBase _0024msb;

	public virtual void _0024JWe(ChatDataSectionBase p1)
	{
		_0024msb = p1;
	}

	public void _0024fWe(int p1, DateTime p2, string p3 = "")
	{
		_0024msb.m_bannedType = p1;
		_0024msb.m_bannedTime = p2;
		_0024msb.m_bannedReason = p3;
		_0024msb._0024wHd();
	}

	public void _0024FWe()
	{
		_0024msb.m_bannedType = 0;
		_0024msb.m_bannedTime = DateTime.MinValue;
		_0024msb.m_bannedReason = string.Empty;
		_0024msb._0024wHd();
	}

	public DateTime _0024gWe()
	{
		return _0024msb.m_bannedTime;
	}

	public string _0024GWe()
	{
		return _0024msb.m_bannedReason;
	}

	public int _0024hWe()
	{
		return _0024msb.m_bannedType;
	}

	public void _0024HWe(ChatReportEntry p1)
	{
		_0024msb.m_chatReportEntries.Add(p1);
		_0024msb._0024wHd();
	}

	public IEnumerable<ChatReportEntry> _0024iWe()
	{
		return _0024msb.m_chatReportEntries;
	}

	public List<string> _0024IWe()
	{
		return _0024msb.m_recentChatPlayerList;
	}

	public void _0024jWe(string p1)
	{
		List<string> recentChatPlayerList = _0024msb.m_recentChatPlayerList;
		if (recentChatPlayerList.Count <= 0 || !(recentChatPlayerList.get_Item(recentChatPlayerList.Count - 1) == p1))
		{
			recentChatPlayerList.RemoveAll((string text) => text == p1);
			if (recentChatPlayerList.Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_RecentContactsMaxCount))
			{
				recentChatPlayerList.RemoveAt(0);
			}
			recentChatPlayerList.Add(p1);
			_0024msb._0024wHd();
		}
	}
}
