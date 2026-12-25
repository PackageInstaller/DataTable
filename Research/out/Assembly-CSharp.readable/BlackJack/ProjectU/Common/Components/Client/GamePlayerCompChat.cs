using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompChat(IGamePlayerCompOwner p1) : GamePlayerCompChatBase(p1), IGamePlayerCompChat, IGamePlayerCompChatBase, IGamePlayerComp, IGamePlayerChatBase, IGamePlayerChat
{
	private Dictionary<ChatChannelType, IChatChannel> _0024sdb = new Dictionary<ChatChannelType, IChatChannel>();

	private Dictionary<string, IChatChannel> _0024Sdb = new Dictionary<string, IChatChannel>();

	private LinkedList<UserSummary> _0024tdb = new LinkedList<UserSummary>();

	private string _0024Tdb = string.Empty;

	private bool _0024udb;

	private IGamePlayerCompFriend _0024Udb;

	private IGamePlayerCompBasicCtx _0024vdb;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024tdb.Clear();
		_0024Sdb.Clear();
		_0024sdb.Clear();
		_0024sdb.Add(ChatChannelType.World, _0024OVd(ChatChannelType.World));
		_0024sdb.Add(ChatChannelType.System, _0024OVd(ChatChannelType.System));
		_0024sdb.Add(ChatChannelType.Recruit, _0024OVd(ChatChannelType.Recruit));
		_0024sdb.Add(ChatChannelType.Guild, _0024OVd(ChatChannelType.Guild));
		_0024sdb.Add(ChatChannelType.Team, _0024OVd(ChatChannelType.Team));
		_0024Udb = _0024NrB()._0024aQD<IGamePlayerCompFriend>("Friend");
		_0024vdb = m_compBasicCtxBase as IGamePlayerCompBasicCtx;
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		m_compBasicCtxBase._0024PUd();
		base._0024FVd(p1);
	}

	public void _0024gVd(ChatChannelType p1, List<ChatInfo> p2)
	{
		foreach (ChatInfo item in p2)
		{
			_0024GVd(p1, item);
		}
	}

	public void _0024GVd(ChatChannelType p1, ChatInfo p2)
	{
		switch (p1)
		{
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
		case ChatChannelType.Recruit:
			_0024RIB(p1)?._0024BVd(p2);
			break;
		case ChatChannelType.Wisper:
		case ChatChannelType.Danmaku:
			break;
		}
	}

	public void _0024hVd(ChatInfo p1, string p2)
	{
		_0024PIB(p1, p2);
	}

	public void _0024HVd(ChatChannelType p1)
	{
		switch (p1)
		{
		case ChatChannelType.Wisper:
			_0024Sdb.Clear();
			break;
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
			_0024RIB(p1)._0024cVd();
			break;
		}
	}

	public void _0024iVd()
	{
		foreach (KeyValuePair<string, IChatChannel> item in _0024Sdb)
		{
			item.Value._0024cVd();
		}
		foreach (KeyValuePair<ChatChannelType, IChatChannel> item2 in _0024sdb)
		{
			item2.Value._0024cVd();
		}
	}

	public IEnumerable<ChatInfo> _0024IVd(ChatChannelType p1, string p2 = null)
	{
		switch (p1)
		{
		case ChatChannelType.Wisper:
			if (!string.IsNullOrEmpty(p2) && _0024Sdb.ContainsKey(p2))
			{
				return _0024Sdb.get_Item(p2)._0024DVd();
			}
			break;
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
		case ChatChannelType.Recruit:
		{
			IEnumerable<ChatInfo> enumerable = _0024RIB(p1)._0024DVd();
			if (_0024Udb._0024CXd().Count == 0)
			{
				return enumerable;
			}
			List<ChatInfo> list = new List<ChatInfo>();
			{
				foreach (ChatInfo item in enumerable)
				{
					if (item.m_playerInfo == null || !_0024Udb._0024hXd(item.m_playerInfo.UserId))
					{
						list.Add(item);
					}
				}
				return list;
			}
		}
		}
		return null;
	}

	public IEnumerable<UserSummary> _0024jVd()
	{
		return _0024tdb;
	}

	public void _0024JVd(UserSummary p1)
	{
		if (p1 != null && !(p1.UserId == m_compBasicCtxBase._0024qkD()))
		{
			_0024Tdb = p1.UserId;
			if (_0024tdb.Find((UserSummary userSummary) => userSummary.UserId == p1.UserId) == null)
			{
				_0024qIB(p1);
			}
			if (!_0024Sdb.ContainsKey(p1.UserId))
			{
				_0024Sdb.Add(p1.UserId, _0024OVd(ChatChannelType.Wisper));
			}
		}
	}

	public UserSummary _0024kVd()
	{
		if (!string.IsNullOrEmpty(_0024Tdb))
		{
			return _0024tdb.Find((UserSummary p1) => p1.UserId == _0024Tdb)?.Value;
		}
		return null;
	}

	public void _0024KVd(string p1)
	{
		_0024QIB(p1);
	}

	public int _0024lVd(ChatChannelType p1, string p2 = null)
	{
		switch (p1)
		{
		case ChatChannelType.Wisper:
		{
			if (string.IsNullOrEmpty(p2))
			{
				return 0;
			}
			if (_0024Sdb.TryGetValue(p2, out var value))
			{
				return value._0024dVd();
			}
			break;
		}
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
			return _0024RIB(p1)._0024dVd();
		}
		return 0;
	}

	public void _0024LVd(ChatChannelType p1, string p2 = null)
	{
		switch (p1)
		{
		case ChatChannelType.Wisper:
		{
			if (!string.IsNullOrEmpty(p2) && _0024Sdb.TryGetValue(p2, out var value))
			{
				value._0024CVd();
			}
			break;
		}
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
			_0024RIB(p1)._0024CVd();
			break;
		}
	}

	public void _0024mVd()
	{
		foreach (KeyValuePair<string, IChatChannel> item in _0024Sdb)
		{
			item.Value?._0024CVd();
		}
	}

	public void _0024MVd()
	{
		_0024mVd();
		foreach (KeyValuePair<ChatChannelType, IChatChannel> item in _0024sdb)
		{
			item.Value._0024CVd();
		}
	}

	public ChatSaveData _0024nVd()
	{
		if (!_0024udb)
		{
			return null;
		}
		ChatSaveData chatSaveData = new ChatSaveData();
		chatSaveData.m_userId = m_compBasicCtxBase._0024qkD();
		chatSaveData.m_recentWisperPlayers = new List<UserSummary>();
		foreach (UserSummary item in _0024tdb)
		{
			chatSaveData.m_recentWisperPlayers.Add(item);
		}
		foreach (KeyValuePair<string, IChatChannel> item2 in _0024Sdb)
		{
			string key = item2.Key;
			_ = item2.Value;
			List<ChatInfo> list = new List<ChatInfo>();
			list.AddRange(item2.Value._0024DVd());
			chatSaveData.m_wisperChatDataDict.Add(key, list);
		}
		_0024udb = false;
		return chatSaveData;
	}

	public void _0024NVd(ChatSaveData p1)
	{
		if (p1.m_userId != m_compBasicCtxBase._0024qkD())
		{
			return;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd().AddDays(-ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChatHistoryRecordStoreTimeLimit));
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChatHistoryRecordStoreMessageLengthLimit);
		int num = 0;
		_0024tdb.Clear();
		foreach (UserSummary recentWisperPlayer in p1.m_recentWisperPlayers)
		{
			_0024tdb.AddLast(recentWisperPlayer);
		}
		_0024Sdb.Clear();
		foreach (KeyValuePair<string, List<ChatInfo>> item in p1.m_wisperChatDataDict)
		{
			IChatChannel chatChannel = _0024OVd(ChatChannelType.Wisper);
			foreach (ChatInfo item2 in item.Value)
			{
				if (item2.m_srcType != ChatSrcType.ChannelLocalSys && !(item2.m_sendTime < dateTime))
				{
					chatChannel._0024BVd(item2, p2: false);
					num++;
				}
			}
			if (chatChannel._0024eVd() > 0)
			{
				_0024Sdb.Add(item.Key, chatChannel);
			}
		}
		if (num <= 0 || num <= configDataConfigableConstInt)
		{
			return;
		}
		double num2 = (double)(num - configDataConfigableConstInt) / (double)num;
		foreach (KeyValuePair<string, IChatChannel> item3 in _0024Sdb)
		{
			IChatChannel value = item3.Value;
			if (value._0024eVd() > 0)
			{
				int num3 = (int)(num2 * (double)value._0024eVd());
				if (num3 > 0)
				{
					value._0024fVd(num3);
				}
			}
		}
	}

	public bool _0024oVd(out int p1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ComplaintIntervalTime);
		if (m_reportTime.AddSeconds(configDataConfigableConstInt) > _0024vdb._0024PUd())
		{
			p1 = 3917;
			return false;
		}
		p1 = 0;
		return true;
	}

	protected virtual IChatChannel _0024OVd(ChatChannelType p1)
	{
		return p1 switch
		{
			_ => (IChatChannel)new ChatChannel(p1, m_compBasicCtxBase._0024qkD()), 
		};
	}

	private void _0024PIB(ChatInfo p1, string p2, bool p3 = true)
	{
		string text = m_compBasicCtxBase._0024qkD();
		bool flag = p1.m_playerInfo.UserId == text;
		if (!flag)
		{
			_0024qIB(p1.m_playerInfo);
		}
		string key = (flag ? p2 : p1.m_playerInfo.UserId);
		if (_0024Sdb.TryGetValue(key, out var value))
		{
			value._0024BVd(p1, p3);
		}
		else
		{
			value = _0024OVd(ChatChannelType.Wisper);
			value._0024BVd(p1, p3);
			_0024Sdb.Add(key, value);
		}
		_0024udb = true;
	}

	private void _0024qIB(UserSummary p1)
	{
		string userId = p1.UserId;
		if (_0024tdb.Count != 0 && _0024tdb.First.Value.UserId == userId)
		{
			_0024tdb.First.Value = p1;
			return;
		}
		LinkedListNode<UserSummary> linkedListNode = _0024tdb.Find((UserSummary userSummary) => userSummary.UserId == p1.UserId);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChatPrivateChatRecentLinkPlayerCountLimit);
		if (linkedListNode == null)
		{
			if (_0024tdb.Count >= configDataConfigableConstInt)
			{
				UserSummary value = _0024tdb.Last.Value;
				_0024tdb.RemoveLast();
				_0024Sdb.Remove(value.UserId);
				if (!string.IsNullOrEmpty(_0024Tdb) && _0024Tdb == value.UserId)
				{
					_0024Tdb = string.Empty;
				}
			}
		}
		else
		{
			_0024tdb.Remove(linkedListNode);
		}
		_0024tdb.AddFirst(p1);
		if (!_0024Sdb.ContainsKey(p1.UserId))
		{
			_0024Sdb.Add(p1.UserId, _0024OVd(ChatChannelType.Wisper));
		}
		if (string.IsNullOrEmpty(_0024Tdb))
		{
			_0024rIB();
		}
	}

	private void _0024QIB(string p1)
	{
		LinkedListNode<UserSummary> linkedListNode = _0024tdb.Find((UserSummary userSummary) => userSummary.UserId == p1);
		if (linkedListNode != null)
		{
			_0024tdb.Remove(linkedListNode);
			_0024Sdb.Remove(p1);
			if (_0024Tdb == p1)
			{
				_0024rIB();
			}
		}
	}

	private void _0024rIB()
	{
		_0024Tdb = ((_0024tdb.Count != 0) ? _0024tdb.First.Value.UserId : null);
	}

	private IChatChannel _0024RIB(ChatChannelType p1)
	{
		_0024sdb.TryGetValue(p1, out var value);
		return value;
	}
}
