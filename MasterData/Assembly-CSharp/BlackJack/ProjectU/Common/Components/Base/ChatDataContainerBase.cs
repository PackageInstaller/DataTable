using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ChatDataContainerBase : IChatDataContainerBase
{
	private ChatDataSectionBase _0024tOb;

	public virtual void _0024Ape(ChatDataSectionBase _1)
	{
		_0024tOb = _1;
	}

	public void _0024wOe(int _1, DateTime _1, string _1 = "")
	{
		_0024tOb.m_bannedType = _1;
		_0024tOb.m_bannedTime = _1;
		_0024tOb.m_bannedReason = _1;
		_0024tOb._0024scd();
	}

	public void _0024WOe()
	{
		_0024tOb.m_bannedType = 0;
		_0024tOb.m_bannedTime = DateTime.MinValue;
		_0024tOb.m_bannedReason = string.Empty;
		_0024tOb._0024scd();
	}

	public DateTime _0024xOe()
	{
		return _0024tOb.m_bannedTime;
	}

	public string _0024XOe()
	{
		return _0024tOb.m_bannedReason;
	}

	public int _0024yOe()
	{
		return _0024tOb.m_bannedType;
	}

	public void _0024YOe(ChatReportEntry _1)
	{
		_0024tOb.m_chatReportEntries.Add(_1);
		_0024tOb._0024scd();
	}

	public IEnumerable<ChatReportEntry> _0024zOe()
	{
		return _0024tOb.m_chatReportEntries;
	}

	public List<string> _0024ZOe()
	{
		return _0024tOb.m_recentChatPlayerList;
	}

	public void _0024ape(string _1)
	{
		List<string> recentChatPlayerList = _0024tOb.m_recentChatPlayerList;
		if (recentChatPlayerList.Count <= 0 || !(recentChatPlayerList.get_Item(recentChatPlayerList.Count - 1) == _1))
		{
			recentChatPlayerList.RemoveAll((string text) => text == _1);
			if (recentChatPlayerList.Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_RecentContactsMaxCount))
			{
				recentChatPlayerList.RemoveAt(0);
			}
			recentChatPlayerList.Add(_1);
			_0024tOb._0024scd();
		}
	}
}
