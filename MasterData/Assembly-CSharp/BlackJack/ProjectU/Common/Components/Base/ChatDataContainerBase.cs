using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ChatDataContainerBase : IChatDataContainerBase
{
	private ChatDataSectionBase _0024PRb;

	public virtual void _0024Uve(ChatDataSectionBase _1)
	{
		_0024PRb = _1;
	}

	public void _0024qve(int _1, DateTime _1, string _1 = "")
	{
		_0024PRb.m_bannedType = _1;
		_0024PRb.m_bannedTime = _1;
		_0024PRb.m_bannedReason = _1;
		_0024PRb._0024uGd();
	}

	public void _0024Qve()
	{
		_0024PRb.m_bannedType = 0;
		_0024PRb.m_bannedTime = DateTime.MinValue;
		_0024PRb.m_bannedReason = string.Empty;
		_0024PRb._0024uGd();
	}

	public DateTime _0024rve()
	{
		return _0024PRb.m_bannedTime;
	}

	public string _0024Rve()
	{
		return _0024PRb.m_bannedReason;
	}

	public int _0024sve()
	{
		return _0024PRb.m_bannedType;
	}

	public void _0024Sve(ChatReportEntry _1)
	{
		_0024PRb.m_chatReportEntries.Add(_1);
		_0024PRb._0024uGd();
	}

	public IEnumerable<ChatReportEntry> _0024tve()
	{
		return _0024PRb.m_chatReportEntries;
	}

	public List<string> _0024Tve()
	{
		return _0024PRb.m_recentChatPlayerList;
	}

	public void _0024uve(string _1)
	{
		List<string> recentChatPlayerList = _0024PRb.m_recentChatPlayerList;
		if (recentChatPlayerList.Count <= 0 || !(recentChatPlayerList.get_Item(recentChatPlayerList.Count - 1) == _1))
		{
			recentChatPlayerList.RemoveAll((string text) => text == _1);
			if (recentChatPlayerList.Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_RecentContactsMaxCount))
			{
				recentChatPlayerList.RemoveAt(0);
			}
			recentChatPlayerList.Add(_1);
			_0024PRb._0024uGd();
		}
	}
}
