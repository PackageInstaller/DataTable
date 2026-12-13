using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompChat(IGamePlayerCompOwner _1) : GamePlayerCompChatBase(_1), IGamePlayerCompChat, IGamePlayerCompChatBase, IGamePlayerComp, IGamePlayerChatBase, IGamePlayerChat
{
	private Dictionary<ChatChannelType, IChatChannel> _0024UCb = new Dictionary<ChatChannelType, IChatChannel>();

	private Dictionary<string, IChatChannel> _0024vCb = new Dictionary<string, IChatChannel>();

	private LinkedList<UserSummary> _0024VCb = new LinkedList<UserSummary>();

	private string _0024wCb = string.Empty;

	private bool _0024WCb;

	private IGamePlayerCompFriend _0024xCb;

	private IGamePlayerCompBasicCtx _0024XCb;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024VCb.Clear();
		_0024vCb.Clear();
		_0024UCb.Clear();
		_0024UCb.Add(ChatChannelType.World, _0024MUd(ChatChannelType.World));
		_0024UCb.Add(ChatChannelType.System, _0024MUd(ChatChannelType.System));
		_0024UCb.Add(ChatChannelType.Recruit, _0024MUd(ChatChannelType.Recruit));
		_0024UCb.Add(ChatChannelType.Guild, _0024MUd(ChatChannelType.Guild));
		_0024UCb.Add(ChatChannelType.Team, _0024MUd(ChatChannelType.Team));
		_0024xCb = _0024fQB()._0024ypD<IGamePlayerCompFriend>("Friend");
		_0024XCb = m_compBasicCtxBase as IGamePlayerCompBasicCtx;
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		m_compBasicCtxBase._0024NTd();
		base._0024DUd(_1);
	}

	public void _0024eUd(ChatChannelType _1, List<ChatInfo> _1)
	{
		foreach (ChatInfo item in _1)
		{
			_0024EUd(_1, item);
		}
	}

	public void _0024EUd(ChatChannelType _1, ChatInfo _1)
	{
		switch (_1)
		{
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
		case ChatChannelType.Recruit:
			_0024jiB(_1)?._0024Zud(_1);
			break;
		case ChatChannelType.Wisper:
		case ChatChannelType.Danmaku:
			break;
		}
	}

	public void _0024fUd(ChatInfo _1, string _1)
	{
		_0024hiB(_1, _1);
	}

	public void _0024FUd(ChatChannelType _1)
	{
		switch (_1)
		{
		case ChatChannelType.Wisper:
			_0024vCb.Clear();
			break;
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
			_0024jiB(_1)._0024aUd();
			break;
		}
	}

	public void _0024gUd()
	{
		foreach (KeyValuePair<string, IChatChannel> item in _0024vCb)
		{
			item.Value._0024aUd();
		}
		foreach (KeyValuePair<ChatChannelType, IChatChannel> item2 in _0024UCb)
		{
			item2.Value._0024aUd();
		}
	}

	public IEnumerable<ChatInfo> _0024GUd(ChatChannelType _1, string _1 = null)
	{
		switch (_1)
		{
		case ChatChannelType.Wisper:
			if (!string.IsNullOrEmpty(_1) && _0024vCb.ContainsKey(_1))
			{
				return _0024vCb.get_Item(_1)._0024BUd();
			}
			break;
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
		case ChatChannelType.Recruit:
		{
			IEnumerable<ChatInfo> enumerable = _0024jiB(_1)._0024BUd();
			if (_0024xCb._0024AWd().Count == 0)
			{
				return enumerable;
			}
			List<ChatInfo> list = new List<ChatInfo>();
			{
				foreach (ChatInfo item in enumerable)
				{
					if (item.m_playerInfo == null || !_0024xCb._0024fWd(item.m_playerInfo.UserId))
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

	public IEnumerable<UserSummary> _0024hUd()
	{
		return _0024VCb;
	}

	public void _0024HUd(UserSummary _1)
	{
		if (_1 != null && !(_1.UserId == m_compBasicCtxBase._0024ojD()))
		{
			_0024wCb = _1.UserId;
			if (_0024VCb.Find((UserSummary userSummary) => userSummary.UserId == _1.UserId) == null)
			{
				_0024HiB(_1);
			}
			if (!_0024vCb.ContainsKey(_1.UserId))
			{
				_0024vCb.Add(_1.UserId, _0024MUd(ChatChannelType.Wisper));
			}
		}
	}

	public UserSummary _0024iUd()
	{
		if (!string.IsNullOrEmpty(_0024wCb))
		{
			return _0024VCb.Find((UserSummary userSummary) => userSummary.UserId == _0024wCb)?.Value;
		}
		return null;
	}

	public void _0024IUd(string _1)
	{
		_0024iiB(_1);
	}

	public int _0024jUd(ChatChannelType _1, string _1 = null)
	{
		switch (_1)
		{
		case ChatChannelType.Wisper:
		{
			if (string.IsNullOrEmpty(_1))
			{
				return 0;
			}
			if (_0024vCb.TryGetValue(_1, out var value))
			{
				return value._0024bUd();
			}
			break;
		}
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
			return _0024jiB(_1)._0024bUd();
		}
		return 0;
	}

	public void _0024JUd(ChatChannelType _1, string _1 = null)
	{
		switch (_1)
		{
		case ChatChannelType.Wisper:
		{
			if (!string.IsNullOrEmpty(_1) && _0024vCb.TryGetValue(_1, out var value))
			{
				value._0024AUd();
			}
			break;
		}
		case ChatChannelType.Team:
		case ChatChannelType.Guild:
		case ChatChannelType.World:
		case ChatChannelType.System:
			_0024jiB(_1)._0024AUd();
			break;
		}
	}

	public void _0024kUd()
	{
		foreach (KeyValuePair<string, IChatChannel> item in _0024vCb)
		{
			item.Value?._0024AUd();
		}
	}

	public void _0024KUd()
	{
		_0024kUd();
		foreach (KeyValuePair<ChatChannelType, IChatChannel> item in _0024UCb)
		{
			item.Value._0024AUd();
		}
	}

	public ChatSaveData _0024lUd()
	{
		if (!_0024WCb)
		{
			return null;
		}
		ChatSaveData chatSaveData = new ChatSaveData();
		chatSaveData.m_userId = m_compBasicCtxBase._0024ojD();
		chatSaveData.m_recentWisperPlayers = new List<UserSummary>();
		foreach (UserSummary item in _0024VCb)
		{
			chatSaveData.m_recentWisperPlayers.Add(item);
		}
		foreach (KeyValuePair<string, IChatChannel> item2 in _0024vCb)
		{
			string key = item2.Key;
			_ = item2.Value;
			List<ChatInfo> list = new List<ChatInfo>();
			list.AddRange(item2.Value._0024BUd());
			chatSaveData.m_wisperChatDataDict.Add(key, list);
		}
		_0024WCb = false;
		return chatSaveData;
	}

	public void _0024LUd(ChatSaveData _1)
	{
		if (_1.m_userId != m_compBasicCtxBase._0024ojD())
		{
			return;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd().AddDays(-ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChatHistoryRecordStoreTimeLimit));
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChatHistoryRecordStoreMessageLengthLimit);
		int num = 0;
		_0024VCb.Clear();
		foreach (UserSummary recentWisperPlayer in _1.m_recentWisperPlayers)
		{
			_0024VCb.AddLast(recentWisperPlayer);
		}
		_0024vCb.Clear();
		foreach (KeyValuePair<string, List<ChatInfo>> item in _1.m_wisperChatDataDict)
		{
			IChatChannel chatChannel = _0024MUd(ChatChannelType.Wisper);
			foreach (ChatInfo item2 in item.Value)
			{
				if (item2.m_srcType != ChatSrcType.ChannelLocalSys && !(item2.m_sendTime < dateTime))
				{
					chatChannel._0024Zud(item2, _1: false);
					num++;
				}
			}
			if (chatChannel._0024cUd() > 0)
			{
				_0024vCb.Add(item.Key, chatChannel);
			}
		}
		if (num <= 0 || num <= configDataConfigableConstInt)
		{
			return;
		}
		double num2 = (double)(num - configDataConfigableConstInt) / (double)num;
		foreach (KeyValuePair<string, IChatChannel> item3 in _0024vCb)
		{
			IChatChannel value = item3.Value;
			if (value._0024cUd() > 0)
			{
				int num3 = (int)(num2 * (double)value._0024cUd());
				if (num3 > 0)
				{
					value._0024dUd(num3);
				}
			}
		}
	}

	public bool _0024mUd(out int _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ComplaintIntervalTime);
		if (m_reportTime.AddSeconds(configDataConfigableConstInt) > _0024XCb._0024NTd())
		{
			_1 = 3917;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual IChatChannel _0024MUd(ChatChannelType _1)
	{
		return _1 switch
		{
			_ => (IChatChannel)new ChatChannel(_1, m_compBasicCtxBase._0024ojD()), 
		};
	}

	private void _0024hiB(ChatInfo _1, string _1, bool _1 = true)
	{
		string text = m_compBasicCtxBase._0024ojD();
		bool flag = _1.m_playerInfo.UserId == text;
		if (!flag)
		{
			_0024HiB(_1.m_playerInfo);
		}
		string key = (flag ? _1 : _1.m_playerInfo.UserId);
		if (_0024vCb.TryGetValue(key, out var value))
		{
			value._0024Zud(_1, _1);
		}
		else
		{
			value = _0024MUd(ChatChannelType.Wisper);
			value._0024Zud(_1, _1);
			_0024vCb.Add(key, value);
		}
		_0024WCb = true;
	}

	private void _0024HiB(UserSummary _1)
	{
		string userId = _1.UserId;
		if (_0024VCb.Count != 0 && _0024VCb.First.Value.UserId == userId)
		{
			_0024VCb.First.Value = _1;
			return;
		}
		LinkedListNode<UserSummary> linkedListNode = _0024VCb.Find((UserSummary userSummary) => userSummary.UserId == _1.UserId);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ChatPrivateChatRecentLinkPlayerCountLimit);
		if (linkedListNode == null)
		{
			if (_0024VCb.Count >= configDataConfigableConstInt)
			{
				UserSummary value = _0024VCb.Last.Value;
				_0024VCb.RemoveLast();
				_0024vCb.Remove(value.UserId);
				if (!string.IsNullOrEmpty(_0024wCb) && _0024wCb == value.UserId)
				{
					_0024wCb = string.Empty;
				}
			}
		}
		else
		{
			_0024VCb.Remove(linkedListNode);
		}
		_0024VCb.AddFirst(_1);
		if (!_0024vCb.ContainsKey(_1.UserId))
		{
			_0024vCb.Add(_1.UserId, _0024MUd(ChatChannelType.Wisper));
		}
		if (string.IsNullOrEmpty(_0024wCb))
		{
			_0024IiB();
		}
	}

	private void _0024iiB(string _1)
	{
		LinkedListNode<UserSummary> linkedListNode = _0024VCb.Find((UserSummary userSummary) => userSummary.UserId == _1);
		if (linkedListNode != null)
		{
			_0024VCb.Remove(linkedListNode);
			_0024vCb.Remove(_1);
			if (_0024wCb == _1)
			{
				_0024IiB();
			}
		}
	}

	private void _0024IiB()
	{
		_0024wCb = ((_0024VCb.Count != 0) ? _0024VCb.First.Value.UserId : null);
	}

	private IChatChannel _0024jiB(ChatChannelType _1)
	{
		_0024UCb.TryGetValue(_1, out var value);
		return value;
	}
}
