using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompChat(IGamePlayerCompOwner _1) : GamePlayerCompChatBase(_1), IGamePlayerCompChat, IGamePlayerCompChatBase, IGamePlayerComp, IGamePlayerChatBase, IGamePlayerChat
{
	private Dictionary<ChatChannelType, IChatChannel> _0024zAb = new Dictionary<ChatChannelType, IChatChannel>();

	private Dictionary<string, IChatChannel> _0024ZAb = new Dictionary<string, IChatChannel>();

	private LinkedList<UserSummary> _0024abb = new LinkedList<UserSummary>();

	private string _0024Abb = string.Empty;

	private bool _0024bbb;

	private IGamePlayerCompFriend _0024Bbb;

	private IGamePlayerCompBasicCtx _0024cbb;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024abb.Clear();
		_0024ZAb.Clear();
		_0024zAb.Clear();
		_0024zAb.Add(ChatChannelType.World, _0024Iqd(ChatChannelType.World));
		_0024zAb.Add(ChatChannelType.System, _0024Iqd(ChatChannelType.System));
		_0024zAb.Add(ChatChannelType.Recruit, _0024Iqd(ChatChannelType.Recruit));
		_0024zAb.Add(ChatChannelType.Guild, _0024Iqd(ChatChannelType.Guild));
		_0024zAb.Add(ChatChannelType.Team, _0024Iqd(ChatChannelType.Team));
		_0024Bbb = _0024kPB()._0024ikD<IGamePlayerCompFriend>("Friend");
		_0024cbb = m_compBasicCtxBase as IGamePlayerCompBasicCtx;
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		m_compBasicCtxBase._0024Jpd();
		base._0024ZPd(_1);
	}

	public void _0024aqd(ChatChannelType _1, List<ChatInfo> _1)
	{
		foreach (ChatInfo item in _1)
		{
			_0024Aqd(_1, item);
		}
	}

	public void _0024Aqd(ChatChannelType _1, ChatInfo _1)
	{
		switch (_1)
		{
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
		case ChatChannelType.Recruit:
			_0024XhB(_1)?._0024VPd(_1);
			break;
		case ChatChannelType.Wisper:
		case ChatChannelType.Danmaku:
			break;
		}
	}

	public void _0024bqd(ChatInfo _1, string _1)
	{
		_0024VhB(_1, _1);
	}

	public void _0024Bqd(ChatChannelType _1)
	{
		switch (_1)
		{
		case ChatChannelType.Wisper:
			_0024ZAb.Clear();
			break;
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
			_0024XhB(_1)._0024wPd();
			break;
		}
	}

	public void _0024cqd()
	{
		foreach (KeyValuePair<string, IChatChannel> item in _0024ZAb)
		{
			item.Value._0024wPd();
		}
		foreach (KeyValuePair<ChatChannelType, IChatChannel> item2 in _0024zAb)
		{
			item2.Value._0024wPd();
		}
	}

	public IEnumerable<ChatInfo> _0024Cqd(ChatChannelType _1, string _1 = null)
	{
		switch (_1)
		{
		case ChatChannelType.Wisper:
			if (!string.IsNullOrEmpty(_1) && _0024ZAb.ContainsKey(_1))
			{
				return _0024ZAb.get_Item(_1)._0024XPd();
			}
			break;
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
		case ChatChannelType.Recruit:
		{
			IEnumerable<ChatInfo> enumerable = _0024XhB(_1)._0024XPd();
			if (_0024Bbb._0024WRd().Count == 0)
			{
				return enumerable;
			}
			List<ChatInfo> list = new List<ChatInfo>();
			{
				foreach (ChatInfo item in enumerable)
				{
					if (item.m_playerInfo == null || !_0024Bbb._0024bsd(item.m_playerInfo.UserId))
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

	public IEnumerable<UserSummary> _0024dqd()
	{
		return _0024abb;
	}

	public void _0024Dqd(UserSummary _1)
	{
		if (_1 != null && !(_1.UserId == m_compBasicCtxBase._0024PeD()))
		{
			_0024Abb = _1.UserId;
			if (_0024abb.Find((UserSummary userSummary) => userSummary.UserId == _1.UserId) == null)
			{
				_0024whB(_1);
			}
			if (!_0024ZAb.ContainsKey(_1.UserId))
			{
				_0024ZAb.Add(_1.UserId, _0024Iqd(ChatChannelType.Wisper));
			}
		}
	}

	public UserSummary _0024eqd()
	{
		if (!string.IsNullOrEmpty(_0024Abb))
		{
			return _0024abb.Find((UserSummary userSummary) => userSummary.UserId == _0024Abb)?.Value;
		}
		return null;
	}

	public void _0024Eqd(string _1)
	{
		_0024WhB(_1);
	}

	public int _0024fqd(ChatChannelType _1, string _1 = null)
	{
		switch (_1)
		{
		case ChatChannelType.Wisper:
		{
			if (string.IsNullOrEmpty(_1))
			{
				return 0;
			}
			if (_0024ZAb.TryGetValue(_1, out var value))
			{
				return value._0024xPd();
			}
			break;
		}
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
			return _0024XhB(_1)._0024xPd();
		}
		return 0;
	}

	public void _0024Fqd(ChatChannelType _1, string _1 = null)
	{
		switch (_1)
		{
		case ChatChannelType.Wisper:
		{
			if (!string.IsNullOrEmpty(_1) && _0024ZAb.TryGetValue(_1, out var value))
			{
				value._0024WPd();
			}
			break;
		}
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
			_0024XhB(_1)._0024WPd();
			break;
		}
	}

	public void _0024gqd()
	{
		foreach (KeyValuePair<string, IChatChannel> item in _0024ZAb)
		{
			item.Value?._0024WPd();
		}
	}

	public void _0024Gqd()
	{
		_0024gqd();
		foreach (KeyValuePair<ChatChannelType, IChatChannel> item in _0024zAb)
		{
			item.Value._0024WPd();
		}
	}

	public ChatSaveData _0024hqd()
	{
		if (!_0024bbb)
		{
			return null;
		}
		ChatSaveData chatSaveData = new ChatSaveData();
		chatSaveData.m_userId = m_compBasicCtxBase._0024PeD();
		chatSaveData.m_recentWisperPlayers = new List<UserSummary>();
		foreach (UserSummary item in _0024abb)
		{
			chatSaveData.m_recentWisperPlayers.Add(item);
		}
		foreach (KeyValuePair<string, IChatChannel> item2 in _0024ZAb)
		{
			string key = item2.Key;
			_ = item2.Value;
			List<ChatInfo> list = new List<ChatInfo>();
			list.AddRange(item2.Value._0024XPd());
			chatSaveData.m_wisperChatDataDict.Add(key, list);
		}
		_0024bbb = false;
		return chatSaveData;
	}

	public void _0024Hqd(ChatSaveData _1)
	{
		if (_1.m_userId != m_compBasicCtxBase._0024PeD())
		{
			return;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd().AddDays(-ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChatHistoryRecordStoreTimeLimit));
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChatHistoryRecordStoreMessageLengthLimit);
		int num = 0;
		_0024abb.Clear();
		foreach (UserSummary recentWisperPlayer in _1.m_recentWisperPlayers)
		{
			_0024abb.AddLast(recentWisperPlayer);
		}
		_0024ZAb.Clear();
		foreach (KeyValuePair<string, List<ChatInfo>> item in _1.m_wisperChatDataDict)
		{
			IChatChannel chatChannel = _0024Iqd(ChatChannelType.Wisper);
			foreach (ChatInfo item2 in item.Value)
			{
				if (item2.m_srcType != ChatSrcType.ChannelLocalSys && !(item2.m_sendTime < dateTime))
				{
					chatChannel._0024VPd(item2, _1: false);
					num++;
				}
			}
			if (chatChannel._0024yPd() > 0)
			{
				_0024ZAb.Add(item.Key, chatChannel);
			}
		}
		if (num <= 0 || num <= configDataConfigableConstInt)
		{
			return;
		}
		double num2 = (double)(num - configDataConfigableConstInt) / (double)num;
		foreach (KeyValuePair<string, IChatChannel> item3 in _0024ZAb)
		{
			IChatChannel value = item3.Value;
			if (value._0024yPd() > 0)
			{
				int num3 = (int)(num2 * (double)value._0024yPd());
				if (num3 > 0)
				{
					value._0024zPd(num3);
				}
			}
		}
	}

	public bool _0024iqd(out int _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ComplaintIntervalTime);
		if (m_reportTime.AddSeconds(configDataConfigableConstInt) > _0024cbb._0024Jpd())
		{
			_1 = 3917;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual IChatChannel _0024Iqd(ChatChannelType _1)
	{
		return _1 switch
		{
			_ => (IChatChannel)new ChatChannel(_1, m_compBasicCtxBase._0024PeD()), 
		};
	}

	private void _0024VhB(ChatInfo _1, string _1, bool _1 = true)
	{
		string text = m_compBasicCtxBase._0024PeD();
		bool flag = _1.m_playerInfo.UserId == text;
		if (!flag)
		{
			_0024whB(_1.m_playerInfo);
		}
		string key = (flag ? _1 : _1.m_playerInfo.UserId);
		if (_0024ZAb.TryGetValue(key, out var value))
		{
			value._0024VPd(_1, _1);
		}
		else
		{
			value = _0024Iqd(ChatChannelType.Wisper);
			value._0024VPd(_1, _1);
			_0024ZAb.Add(key, value);
		}
		_0024bbb = true;
	}

	private void _0024whB(UserSummary _1)
	{
		string userId = _1.UserId;
		if (_0024abb.Count != 0 && _0024abb.First.Value.UserId == userId)
		{
			_0024abb.First.Value = _1;
			return;
		}
		LinkedListNode<UserSummary> linkedListNode = _0024abb.Find((UserSummary userSummary) => userSummary.UserId == _1.UserId);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChatPrivateChatRecentLinkPlayerCountLimit);
		if (linkedListNode == null)
		{
			if (_0024abb.Count >= configDataConfigableConstInt)
			{
				UserSummary value = _0024abb.Last.Value;
				_0024abb.RemoveLast();
				_0024ZAb.Remove(value.UserId);
				if (!string.IsNullOrEmpty(_0024Abb) && _0024Abb == value.UserId)
				{
					_0024Abb = string.Empty;
				}
			}
		}
		else
		{
			_0024abb.Remove(linkedListNode);
		}
		_0024abb.AddFirst(_1);
		if (!_0024ZAb.ContainsKey(_1.UserId))
		{
			_0024ZAb.Add(_1.UserId, _0024Iqd(ChatChannelType.Wisper));
		}
		if (string.IsNullOrEmpty(_0024Abb))
		{
			_0024xhB();
		}
	}

	private void _0024WhB(string _1)
	{
		LinkedListNode<UserSummary> linkedListNode = _0024abb.Find((UserSummary userSummary) => userSummary.UserId == _1);
		if (linkedListNode != null)
		{
			_0024abb.Remove(linkedListNode);
			_0024ZAb.Remove(_1);
			if (_0024Abb == _1)
			{
				_0024xhB();
			}
		}
	}

	private void _0024xhB()
	{
		_0024Abb = ((_0024abb.Count != 0) ? _0024abb.First.Value.UserId : null);
	}

	private IChatChannel _0024XhB(ChatChannelType _1)
	{
		_0024zAb.TryGetValue(_1, out var value);
		return value;
	}
}
